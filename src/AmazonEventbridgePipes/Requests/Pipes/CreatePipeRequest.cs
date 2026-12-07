using AmazonEventbridgePipes.Models;

namespace AmazonEventbridgePipes.Requests.Pipes;

/// <summary>
/// The inputs of the CreatePipe operation.
/// </summary>
public sealed record CreatePipeRequest
{
    /// <summary>
    /// The name of the pipe.
    /// </summary>
    public required string Name { get; init; }

    public V1PipesRequest? Body { get; init; }
}
