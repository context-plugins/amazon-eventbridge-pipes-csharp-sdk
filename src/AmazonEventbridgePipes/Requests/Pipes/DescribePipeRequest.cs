namespace AmazonEventbridgePipes.Requests.Pipes;

/// <summary>
/// The inputs of the DescribePipe operation.
/// </summary>
public sealed record DescribePipeRequest
{
    /// <summary>
    /// The name of the pipe.
    /// </summary>
    public required string Name { get; init; }
}
