namespace AmazonEventbridgePipes.Requests.Pipes;

/// <summary>
/// The inputs of the DeletePipe operation.
/// </summary>
public sealed record DeletePipeRequest
{
    /// <summary>
    /// The name of the pipe.
    /// </summary>
    public required string Name { get; init; }
}
