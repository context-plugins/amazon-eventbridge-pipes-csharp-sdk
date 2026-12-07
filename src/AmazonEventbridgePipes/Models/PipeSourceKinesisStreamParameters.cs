using System;
using System.Text.Json.Serialization;
using AmazonEventbridgePipes.Core.Models;

namespace AmazonEventbridgePipes.Models;

public record PipeSourceKinesisStreamParameters
{
    /// <summary>
    /// The maximum number of records to include in each batch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BatchSize")]
    public int? BatchSize { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeadLetterConfig")]
    public DeadLetterConfig? DeadLetterConfig { get; init; }

    /// <summary>
    /// Define how to handle item process failures. AUTOMATIC_BISECT halves each batch and retry each half until all the records are processed or there is one failed message left in the batch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OnPartialBatchItemFailure")]
    public string? OnPartialBatchItemFailure { get; init; }

    /// <summary>
    /// The maximum length of a time to wait for events.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaximumBatchingWindowInSeconds")]
    public int? MaximumBatchingWindowInSeconds { get; init; }

    /// <summary>
    /// Discard records older than the specified age. The default value is -1, which sets the maximum age to infinite. When the value is set to infinite, EventBridge never discards old records.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaximumRecordAgeInSeconds")]
    public int? MaximumRecordAgeInSeconds { get; init; }

    /// <summary>
    /// Discard records after the specified number of retries. The default value is -1, which sets the maximum number of retries to infinite. When MaximumRetryAttempts is infinite, EventBridge retries failed records until the record expires in the event source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaximumRetryAttempts")]
    public int? MaximumRetryAttempts { get; init; }

    /// <summary>
    /// The number of batches to process concurrently from each shard. The default value is 1.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ParallelizationFactor")]
    public int? ParallelizationFactor { get; init; }

    /// <summary>
    /// The position in a stream from which to start reading.
    /// </summary>
    [JsonPropertyName("StartingPosition")]
    public required string StartingPosition
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// With StartingPosition set to AT_TIMESTAMP, the time from which to start reading, in Unix time seconds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartingPositionTimestamp")]
    public DateTimeOffset? StartingPositionTimestamp { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
