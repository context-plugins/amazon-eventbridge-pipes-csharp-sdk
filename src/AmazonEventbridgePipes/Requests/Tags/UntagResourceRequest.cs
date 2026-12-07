using System.Collections.Generic;

namespace AmazonEventbridgePipes.Requests.Tags;

/// <summary>
/// The inputs of the UntagResource operation.
/// </summary>
public sealed record UntagResourceRequest
{
    /// <summary>
    /// The ARN of the pipe.
    /// </summary>
    public required string ResourceArn { get; init; }

    /// <summary>
    /// The list of tag keys to remove from the pipe.
    /// </summary>
    public required IReadOnlyList<string> TagKeys { get; init; }
}
