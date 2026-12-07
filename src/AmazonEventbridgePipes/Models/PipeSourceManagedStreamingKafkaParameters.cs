using System;
using System.Text.Json.Serialization;
using AmazonEventbridgePipes.Core.Models;

namespace AmazonEventbridgePipes.Models;

public record PipeSourceManagedStreamingKafkaParameters
{
    /// <summary>
    /// The name of the topic that the pipe will read from.
    /// </summary>
    [JsonPropertyName("TopicName")]
    public required string TopicName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The position in a stream from which to start reading.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartingPosition")]
    public string? StartingPosition { get; init; }

    /// <summary>
    /// The maximum number of records to include in each batch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BatchSize")]
    public int? BatchSize { get; init; }

    /// <summary>
    /// The maximum length of a time to wait for events.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaximumBatchingWindowInSeconds")]
    public int? MaximumBatchingWindowInSeconds { get; init; }

    /// <summary>
    /// The name of the destination queue to consume.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConsumerGroupID")]
    public string? ConsumerGroupId { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Credentials")]
    public MskAccessCredentials? Credentials { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
