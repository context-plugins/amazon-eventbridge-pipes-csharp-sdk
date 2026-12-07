using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEventbridgePipes.Core.Extensions;
using AmazonEventbridgePipes.Core.Models;

namespace AmazonEventbridgePipes.Models;

public record PipeSourceSelfManagedKafkaParameters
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
    /// An array of server URLs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdditionalBootstrapServers")]
    public IReadOnlyList<string>? AdditionalBootstrapServers { get; init; }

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
    public SelfManagedKafkaAccessConfigurationCredentials? Credentials { get; init; }

    /// <summary>
    /// The ARN of the Secrets Manager secret used for certification.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServerRootCaCertificate")]
    public string? ServerRootCaCertificate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Vpc")]
    public SelfManagedKafkaAccessConfigurationVpc? Vpc { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PipeSourceSelfManagedKafkaParameters? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TopicName.ValueEquals(other.TopicName)
            && StartingPosition.ValueEquals(other.StartingPosition)
            && AdditionalBootstrapServers.ValueEquals(other.AdditionalBootstrapServers)
            && BatchSize.ValueEquals(other.BatchSize)
            && MaximumBatchingWindowInSeconds.ValueEquals(other.MaximumBatchingWindowInSeconds)
            && ConsumerGroupId.ValueEquals(other.ConsumerGroupId)
            && Credentials.ValueEquals(other.Credentials)
            && ServerRootCaCertificate.ValueEquals(other.ServerRootCaCertificate)
            && Vpc.ValueEquals(other.Vpc)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TopicName);
        hash.AddValue(StartingPosition);
        hash.AddValue(AdditionalBootstrapServers);
        hash.AddValue(BatchSize);
        hash.AddValue(MaximumBatchingWindowInSeconds);
        hash.AddValue(ConsumerGroupId);
        hash.AddValue(Credentials);
        hash.AddValue(ServerRootCaCertificate);
        hash.AddValue(Vpc);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
