using System.Threading.Channels;
using Shared;

namespace Server;

public enum JobStatus
{
    Pending,
    Processing,
    Completed,
    Failed
}

public sealed class Job(string id, string query)
{
    private readonly Channel<JobEvent> _events = Channel.CreateUnbounded<JobEvent>(
        new UnboundedChannelOptions
        {
            SingleReader = true,
            SingleWriter = false
        });

    public string Id { get; } = id;
    public string Query { get; } = query;
    public JobStatus Status { get; private set; } = JobStatus.Pending;
    public CancellationTokenSource Cancellation { get; } = new();

    public void MarkProcessing() => Status = JobStatus.Processing;

    public void Publish(JobEvent e) => _events.Writer.TryWrite(e);

    public void Finish(JobStatus finalStatus)
    {
        Status = finalStatus;
        _events.Writer.TryComplete();
    }

    public IAsyncEnumerable<JobEvent> Stream(CancellationToken ct) => _events.Reader.ReadAllAsync(ct);
}
