using System;
using System.Text.Json.Serialization;
using AmazonEventbridgePipes.Core.Models;

namespace AmazonEventbridgePipes.Models;

public record PipeSourceRabbitMqBrokerParameters
{
    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("Credentials")]
    public required MqBrokerAccessCredentials Credentials
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the destination queue to consume.
    /// </summary>
    [JsonPropertyName("QueueName")]
    public required string QueueName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the virtual host associated with the source broker.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VirtualHost")]
    public string? VirtualHost { get; init; }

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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
