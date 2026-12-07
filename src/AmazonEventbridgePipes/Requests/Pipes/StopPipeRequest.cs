namespace AmazonEventbridgePipes.Requests.Pipes;

/// <summary>
/// The inputs of the StopPipe operation.
/// </summary>
public sealed record StopPipeRequest
{
    /// <summary>
    /// The name of the pipe.
    /// </summary>
    public required string Name { get; init; }
}
