using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEventbridgePipes.Core.Extensions;
using AmazonEventbridgePipes.Core.Models;

namespace AmazonEventbridgePipes.Models;

public record PipeLogConfigurationParameters
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3LogDestination")]
    public S3LogDestinationParameters? S3LogDestination { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirehoseLogDestination")]
    public FirehoseLogDestinationParameters? FirehoseLogDestination { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CloudwatchLogsLogDestination")]
    public CloudwatchLogsLogDestinationParameters? CloudwatchLogsLogDestination { get; init; }

    /// <summary>
    /// The level of logging detail to include. This applies to all log destinations for the pipe. For more information, see Specifying EventBridge Pipes log level in the Amazon EventBridge User Guide.
    /// </summary>
    [JsonPropertyName("Level")]
    public required string Level
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specify ALL to include the execution data (specifically, the payload, awsRequest, and awsResponse fields) in the log messages for this pipe. This applies to all log destinations for the pipe. For more information, see Including execution data in logs in the Amazon EventBridge User Guide. By default, execution data is not included.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IncludeExecutionData")]
    public IReadOnlyList<string>? IncludeExecutionData { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PipeLogConfigurationParameters? other)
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
