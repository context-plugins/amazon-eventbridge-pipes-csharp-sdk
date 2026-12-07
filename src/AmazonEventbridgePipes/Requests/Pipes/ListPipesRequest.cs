namespace AmazonEventbridgePipes.Requests.Pipes;

/// <summary>
/// The inputs of the ListPipes operation.
/// </summary>
public sealed record ListPipesRequest
{
    /// <summary>
    /// A value that will return a subset of the pipes associated with this account. For example, "NamePrefix": "ABC" will return all endpoints with "ABC" in the name.
    /// </summary>
    public string? NamePrefix { get; init; }

    /// <summary>
    /// The state the pipe should be in.
    /// </summary>
    public string? DesiredState { get; init; }

    /// <summary>
    /// The state the pipe is in.
    /// </summary>
    public string? CurrentState { get; init; }

    /// <summary>
    /// The prefix matching the pipe source.
    /// </summary>
    public string? SourcePrefix { get; init; }

    /// <summary>
    /// The prefix matching the pipe target.
    /// </summary>
    public string? TargetPrefix { get; init; }

    /// <summary>
    /// If nextToken is returned, there are more results available. The value of nextToken is a unique pagination token for each page. Make the call again using the returned token to retrieve the next page. Keep all other arguments unchanged. Each pagination token expires after 24 hours. Using an expired pagination token will return an HTTP 400 InvalidToken error.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of pipes to include in the response.
    /// </summary>
    public int? Limit { get; init; }
}
