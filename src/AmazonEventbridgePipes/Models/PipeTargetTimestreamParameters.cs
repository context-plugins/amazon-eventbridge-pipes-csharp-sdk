using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEventbridgePipes.Core.Extensions;
using AmazonEventbridgePipes.Core.Models;

namespace AmazonEventbridgePipes.Models;

public record PipeTargetTimestreamParameters
{
    /// <summary>
    /// Dynamic path to the source data field that represents the time value for your data.
    /// </summary>
    [JsonPropertyName("TimeValue")]
    public required string TimeValue
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The granularity of the time units used. Default is MILLISECONDS. Required if TimeFieldType is specified as EPOCH.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EpochTimeUnit")]
    public string? EpochTimeUnit { get; init; }

    /// <summary>
    /// The type of time value used. The default is EPOCH.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimeFieldType")]
    public string? TimeFieldType { get; init; }

    /// <summary>
    /// How to format the timestamps. For example, yyyy-MM-dd'T'HH:mm:ss'Z'. Required if TimeFieldType is specified as TIMESTAMP_FORMAT.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimestampFormat")]
    public string? TimestampFormat { get; init; }

    /// <summary>
    /// 64 bit version value or source data field that represents the version value for your data. Write requests with a higher version number will update the existing measure values of the record and version. In cases where the measure value is the same, the version will still be updated. Default value is 1. Timestream for LiveAnalytics does not support updating partial measure values in a record. Write requests for duplicate data with a higher version number will update the existing measure value and version. In cases where the measure value is the same, Version will still be updated. Default value
    /// </summary>
    [JsonPropertyName("VersionValue")]
    public required string VersionValue
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Map source data to dimensions in the target Timestream for LiveAnalytics table. For more information, see Amazon Timestream for LiveAnalytics concepts
    /// </summary>
    [JsonPropertyName("DimensionMappings")]
    public required IReadOnlyList<DimensionMapping> DimensionMappings
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Mappings of single source data fields to individual records in the specified Timestream for LiveAnalytics table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SingleMeasureMappings")]
    public IReadOnlyList<SingleMeasureMapping>? SingleMeasureMappings { get; init; }

    /// <summary>
    /// Maps multiple measures from the source event to the same record in the specified Timestream for LiveAnalytics table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MultiMeasureMappings")]
    public IReadOnlyList<MultiMeasureMapping>? MultiMeasureMappings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PipeTargetTimestreamParameters? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TimeValue.ValueEquals(other.TimeValue)
            && EpochTimeUnit.ValueEquals(other.EpochTimeUnit)
            && TimeFieldType.ValueEquals(other.TimeFieldType)
            && TimestampFormat.ValueEquals(other.TimestampFormat)
            && VersionValue.ValueEquals(other.VersionValue)
            && DimensionMappings.ValueEquals(other.DimensionMappings)
            && SingleMeasureMappings.ValueEquals(other.SingleMeasureMappings)
            && MultiMeasureMappings.ValueEquals(other.MultiMeasureMappings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TimeValue);
        hash.AddValue(EpochTimeUnit);
        hash.AddValue(TimeFieldType);
        hash.AddValue(TimestampFormat);
        hash.AddValue(VersionValue);
        hash.AddValue(DimensionMappings);
        hash.AddValue(SingleMeasureMappings);
        hash.AddValue(MultiMeasureMappings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
