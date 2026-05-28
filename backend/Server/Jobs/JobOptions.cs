namespace Server;

public sealed class JobOptions
{
    public const string SectionName = "Jobs";

    /// <summary>How many images go through the pipeline concurrently.</summary>
    public int MaxConcurrency { get; set; } = 3;

    /// <summary>How many of the most-liked images to keep and process.</summary>
    public int TopCount { get; set; } = 10;
}
