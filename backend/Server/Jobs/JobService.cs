using System.Collections.Concurrent;
using Download;
using Microsoft.Extensions.Options;
using Resize;
using Shared;

namespace Server;

/// <summary>
/// Orchestrates image jobs: creates them, runs the pipeline in the background, and
/// exposes each job's event stream. Jobs live in an in-memory thread-safe dictionary
/// (the pipeline mutates a job from several parallel tasks at once); a database or
/// distributed cache could replace the store without changing callers.
/// </summary>
public sealed class JobService : IJobService
{
    private readonly ConcurrentDictionary<string, Job> _jobs = new();
    private readonly IImageDownloadService _downloadService;
    private readonly IImageResizeService _resizeService;
    private readonly JobOptions _options;
    private readonly ILogger<JobService> _logger;

    public JobService(
        IImageDownloadService downloadService,
        IImageResizeService resizeService,
        IOptions<JobOptions> options,
        ILogger<JobService> logger)
    {
        _downloadService = downloadService;
        _resizeService = resizeService;
        _options = options.Value;
        _logger = logger;
    }

    public Job CreateJob(string query)
    {
        var job = new Job(Guid.NewGuid().ToString(), query);
        _jobs[job.Id] = job;

        // Fire-and-forget: image processing pipeline as a background task (Similar to put job in some queue)
        _ = Task.Run(() => ProcessAsync(job));

        return job;
    }

    public IAsyncEnumerable<JobEvent>? Subscribe(string jobId, CancellationToken ct)
    {
        return _jobs.TryGetValue(jobId, out var job)
            ? job.Stream(ct)
            : null;
    }

    // main image processing pipeline
    private async Task ProcessAsync(Job job)
    {
        var cancellationToken = job.Cancellation.Token;
        try
        {
            job.MarkProcessing();

            var candidates = await _downloadService.SearchAsync(job.Query, cancellationToken);
            var selected = candidates
                .OrderByDescending(c => c.Likes)
                .Take(_options.TopCount)
                .ToList();

            var processed = 0;
            var failed = 0;

            await Parallel.ForEachAsync(
                selected,
                new ParallelOptions
                {
                    MaxDegreeOfParallelism = _options.MaxConcurrency,
                    CancellationToken = cancellationToken
                },
                async (candidate, ct) =>
                {
                    try
                    {
                        // optional, download to disk and return path
                        var originalBytes = await _downloadService.DownloadOriginalAsync(candidate, ct);
                        var resized = await _resizeService.ResizeAsync(candidate, originalBytes, ct);
                        job.Publish(JobEvents.ImageComplete(resized));
                        Interlocked.Increment(ref processed);
                    }
                    catch (Exception ex) when (!ct.IsCancellationRequested)
                    {
                        // A single image failing must not stop the others.
                        job.Publish(JobEvents.ImageFailed(candidate.Id, ex.Message));
                        Interlocked.Increment(ref failed);
                        _logger.LogWarning(ex, "Image {ImageId} failed in job {JobId}", candidate.Id, job.Id);
                    }
                });

            job.Publish(JobEvents.Complete(processed, failed));
            job.Finish(JobStatus.Completed);
        }
        catch (OperationCanceledException)
        {
            job.Finish(JobStatus.Failed);
        }
        catch (Exception ex)
        {
            // A failure here (e.g. the Unsplash search itself) fails the whole job.
            _logger.LogError(ex, "Job {JobId} failed", job.Id);
            job.Publish(JobEvents.Error(ex.Message));
            job.Finish(JobStatus.Failed);
        }
    }
}
