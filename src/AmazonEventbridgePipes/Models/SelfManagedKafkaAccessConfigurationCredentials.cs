using System.Text.Json.Serialization;
using AmazonEventbridgePipes.Core.Models;

namespace AmazonEventbridgePipes.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record SelfManagedKafkaAccessConfigurationCredentials
{
    /// <summary>
    /// The ARN of the Secrets Manager secret.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BasicAuth")]
    public string? BasicAuth { get; init; }

    /// <summary>
    /// The ARN of the Secrets Manager secret.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SaslScram512Auth")]
    public string? SaslScram512Auth { get; init; }

    /// <summary>
    /// The ARN of the Secrets Manager secret.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SaslScram256Auth")]
    public string? SaslScram256Auth { get; init; }

    /// <summary>
    /// The ARN of the Secrets Manager secret.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientCertificateTlsAuth")]
    public string? ClientCertificateTlsAuth { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
