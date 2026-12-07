using System.Text.Json.Serialization;
using AmazonEventbridgePipes.Core.Models;

namespace AmazonEventbridgePipes.Models;

public record UpdatePipeSourceSelfManagedKafkaParameters
{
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
}
