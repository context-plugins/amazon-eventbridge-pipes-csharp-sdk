using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEventbridgePipes.Core.Extensions;
using AmazonEventbridgePipes.Core.Models;

namespace AmazonEventbridgePipes.Models;

public record PipeLogConfiguration
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3LogDestination")]
    public S3LogDestination? S3LogDestination { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirehoseLogDestination")]
    public FirehoseLogDestination? FirehoseLogDestination { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CloudwatchLogsLogDestination")]
    public CloudwatchLogsLogDestination? CloudwatchLogsLogDestination { get; init; }

    /// <summary>
    /// The level of logging detail to include. This applies to all log destinations for the pipe.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Level")]
    public string? Level { get; init; }

    /// <summary>
    /// Whether the execution data (specifically, the payload, awsRequest, and awsResponse fields) is included in the log messages for this pipe. This applies to all log destinations for the pipe. For more information, see Including execution data in logs in the Amazon EventBridge User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IncludeExecutionData")]
    public IReadOnlyList<string>? IncludeExecutionData { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PipeLogConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return S3LogDestination.ValueEquals(other.S3LogDestination)
            && FirehoseLogDestination.ValueEquals(other.FirehoseLogDestination)
            && CloudwatchLogsLogDestination.ValueEquals(other.CloudwatchLogsLogDestination)
            && Level.ValueEquals(other.Level)
            && IncludeExecutionData.ValueEquals(other.IncludeExecutionData)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(S3LogDestination);
        hash.AddValue(FirehoseLogDestination);
        hash.AddValue(CloudwatchLogsLogDestination);
        hash.AddValue(Level);
        hash.AddValue(IncludeExecutionData);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
