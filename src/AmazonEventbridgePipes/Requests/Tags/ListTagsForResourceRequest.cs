namespace AmazonEventbridgePipes.Requests.Tags;

/// <summary>
/// The inputs of the ListTagsForResource operation.
/// </summary>
public sealed record ListTagsForResourceRequest
{
    /// <summary>
    /// The ARN of the pipe for which you want to view tags.
    /// </summary>
    public required string ResourceArn { get; init; }
}
