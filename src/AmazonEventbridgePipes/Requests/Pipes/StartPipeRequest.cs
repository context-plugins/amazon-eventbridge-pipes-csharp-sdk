namespace AmazonEventbridgePipes.Requests.Pipes;

/// <summary>
/// The inputs of the StartPipe operation.
/// </summary>
public sealed record StartPipeRequest
{
    /// <summary>
    /// The name of the pipe.
    /// </summary>
    public required string Name { get; init; }
}
