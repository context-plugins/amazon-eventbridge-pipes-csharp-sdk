using System.Text.Json.Serialization;
using AmazonEventbridgePipes.Core.Models;

namespace AmazonEventbridgePipes.Models;

public record Filter
{
    /// <summary>
    /// The event pattern.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Pattern")]
    public string? Pattern { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
