using System;
using System.Text.Json.Serialization;
using AmazonEventbridgePipes.Core.Models;

namespace AmazonEventbridgePipes.Models;

public record DimensionMapping
{
    /// <summary>
    /// Dynamic path to the dimension value in the source event.
    /// </summary>
    [JsonPropertyName("DimensionValue")]
    public required string DimensionValue
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The data type of the dimension for the time-series data.
    /// </summary>
    [JsonPropertyName("DimensionValueType")]
    public required string DimensionValueType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The metadata attributes of the time series. For example, the name and Availability Zone of an Amazon EC2 instance or the name of the manufacturer of a wind turbine are dimensions.
    /// </summary>
    [JsonPropertyName("DimensionName")]
    public required string DimensionName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
