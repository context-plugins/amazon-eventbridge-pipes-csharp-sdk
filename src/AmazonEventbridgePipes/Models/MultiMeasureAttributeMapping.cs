using System;
using System.Text.Json.Serialization;
using AmazonEventbridgePipes.Core.Models;

namespace AmazonEventbridgePipes.Models;

public record MultiMeasureAttributeMapping
{
    /// <summary>
    /// Dynamic path to the measurement attribute in the source event.
    /// </summary>
    [JsonPropertyName("MeasureValue")]
    public required string MeasureValue
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Data type of the measurement attribute in the source event.
    /// </summary>
    [JsonPropertyName("MeasureValueType")]
    public required string MeasureValueType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Target measure name to be used.
    /// </summary>
    [JsonPropertyName("MultiMeasureAttributeName")]
    public required string MultiMeasureAttributeName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
