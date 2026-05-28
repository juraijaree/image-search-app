using System.Net.ServerSentEvents;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Shared;

namespace Server;

public static class ImageJobEndpoints
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public static IEndpointRouteBuilder MapImageJobEndpoints(this IEndpointRouteBuilder app)
    {
        // Create a job and start processing
        app.MapPost("/api/image-jobs", (string? query, IJobService jobs) =>
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return Results.BadRequest(new { error = "A non-empty 'query' is required." });
            }

            var job = jobs.CreateJob(query.Trim());

            return Results.Accepted($"/api/image-jobs/{job.Id}", new { jobId = job.Id });
        });

        // Stream job progress as Server-Sent Events until the job completes or fails.
        app.MapGet("/api/image-jobs/{jobId}", (string jobId, IJobService jobs, CancellationToken cancellationToken) =>
        {
            var events = jobs.Subscribe(jobId, cancellationToken);
            if (events is null)
            {
                return Results.NotFound(new { error = $"Job '{jobId}' was not found." });
            }

            return TypedResults.ServerSentEvents(ToSseItems(events, cancellationToken));
        });

        return app;
    }

    // Serialize each payload by its concrete type (avoids the System.Text.Json
    // "serialize as object" pitfall) and emit it as a raw string SSE item so the
    // event name and JSON data land on the wire exactly as intended.
    private static async IAsyncEnumerable<SseItem<string>> ToSseItems(
        IAsyncEnumerable<JobEvent> events,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        await foreach (var jobEvent in events.WithCancellation(cancellationToken))
        {
            var json = JsonSerializer.Serialize(jobEvent.Data, jobEvent.Data.GetType(), JsonOptions);
            yield return new SseItem<string>(json, jobEvent.Name);
        }
    }
}
