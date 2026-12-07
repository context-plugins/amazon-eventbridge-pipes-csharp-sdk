using AmazonEventbridgePipes.Models;

namespace AmazonEventbridgePipes.Requests.Pipes;

/// <summary>
/// The inputs of the UpdatePipe operation.
/// </summary>
public sealed record UpdatePipeRequest
{
    /// <summary>
    /// The name of the pipe.
    /// </summary>
    public required string Name { get; init; }

    public V1PipesRequestUpdatePipe? Body { get; init; }
}
