using Shared;

namespace Server;

public interface IJobService
{
    Job CreateJob(string query);
    IAsyncEnumerable<JobEvent>? Subscribe(string jobId, CancellationToken cancellationToken);
}
