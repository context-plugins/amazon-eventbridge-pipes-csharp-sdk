using System;
using System.Text.Json.Serialization;
using AmazonEventbridgePipes.Core.Models;

namespace AmazonEventbridgePipes.Models;

public record SingleMeasureMapping
{
    /// <summary>
    /// Dynamic path of the source field to map to the measure in the record.
    /// </summary>
    [JsonPropertyName("MeasureValue")]
    public required string MeasureValue
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Data type of the source field.
    /// </summary>
    [JsonPropertyName("MeasureValueType")]
    public required string MeasureValueType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Target measure name for the measurement attribute in the Timestream table.
    /// </summary>
    [JsonPropertyName("MeasureName")]
    public required string MeasureName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
