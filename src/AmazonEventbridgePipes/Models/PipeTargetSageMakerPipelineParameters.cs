using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEventbridgePipes.Core.Extensions;
using AmazonEventbridgePipes.Core.Models;

namespace AmazonEventbridgePipes.Models;

public record PipeTargetSageMakerPipelineParameters
{
    /// <summary>
    /// List of Parameter names and values for SageMaker Model Building Pipeline execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PipelineParameterList")]
    public IReadOnlyList<SageMakerPipelineParameter>? PipelineParameterList { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PipeTargetSageMakerPipelineParameters? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PipelineParameterList.ValueEquals(other.PipelineParameterList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PipelineParameterList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
