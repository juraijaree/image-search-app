namespace Shared;

/// <summary>
/// One server-sent event: <see cref="Name"/> becomes the SSE <c>event:</c> line
/// and <see cref="Data"/> is serialized to JSON for the <c>data:</c> line.
/// </summary>
public interface IJobEventData { }

public sealed record JobEvent(string Name, IJobEventData Data);

public static class JobEventNames
{
    public const string ImageComplete = "image_complete";
    public const string ImageFailed = "image_failed";
    public const string Complete = "complete";
    public const string Error = "error";
}

public sealed record ImageCompletePayload(
    string ImageId,
    string ThumbnailUrl,
    string SmallUrl,
    string Author,
    int Likes) : IJobEventData
{
    public string Status => "completed";
}

public sealed record ImageFailedPayload(string ImageId, string Error) : IJobEventData
{
    public string Status => "failed";
}

public sealed record JobCompletePayload(int TotalProcessed, int TotalFailed) : IJobEventData;

public sealed record JobErrorPayload(string Error) : IJobEventData;

public static class JobEvents
{
    public static JobEvent ImageComplete(ResizedImage image) => new(
        JobEventNames.ImageComplete,
        new ImageCompletePayload(image.Id, image.ThumbnailUrl, image.SmallUrl, image.Author, image.Likes));

    public static JobEvent ImageFailed(string imageId, string error) => new(
        JobEventNames.ImageFailed,
        new ImageFailedPayload(imageId, error));

    public static JobEvent Complete(int totalProcessed, int totalFailed) => new(
        JobEventNames.Complete,
        new JobCompletePayload(totalProcessed, totalFailed));

    public static JobEvent Error(string error) => new(
        JobEventNames.Error,
        new JobErrorPayload(error));
}
