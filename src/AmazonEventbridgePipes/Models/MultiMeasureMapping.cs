using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEventbridgePipes.Core.Extensions;
using AmazonEventbridgePipes.Core.Models;

namespace AmazonEventbridgePipes.Models;

public record MultiMeasureMapping
{
    /// <summary>
    /// The name of the multiple measurements per record (multi-measure).
    /// </summary>
    [JsonPropertyName("MultiMeasureName")]
    public required string MultiMeasureName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Mappings that represent multiple source event fields mapped to measures in the same Timestream for LiveAnalytics record.
    /// </summary>
    [JsonPropertyName("MultiMeasureAttributeMappings")]
    public required IReadOnlyList<MultiMeasureAttributeMapping> MultiMeasureAttributeMappings
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MultiMeasureMapping? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MultiMeasureName.ValueEquals(other.MultiMeasureName)
            && MultiMeasureAttributeMappings.ValueEquals(other.MultiMeasureAttributeMappings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MultiMeasureName);
        hash.AddValue(MultiMeasureAttributeMappings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
