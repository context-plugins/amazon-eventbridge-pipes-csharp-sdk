using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEventbridgePipes.Core.Extensions;
using AmazonEventbridgePipes.Core.Models;

namespace AmazonEventbridgePipes.Models;

public record PipeEnrichmentHttpParameters
{
    /// <summary>
    /// The path parameter values to be used to populate API Gateway REST API or EventBridge ApiDestination path wildcards ("*").
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PathParameterValues")]
    public IReadOnlyList<string>? PathParameterValues { get; init; }

    /// <summary>
    /// The headers that need to be sent as part of request invoking the API Gateway REST API or EventBridge ApiDestination.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HeaderParameters")]
    public IReadOnlyDictionary<string, string>? HeaderParameters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The query string keys/values that need to be sent as part of request invoking the API Gateway REST API or EventBridge ApiDestination.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueryStringParameters")]
    public IReadOnlyDictionary<string, string>? QueryStringParameters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PipeEnrichmentHttpParameters? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PathParameterValues.ValueEquals(other.PathParameterValues)
            && HeaderParameters.ValueEquals(other.HeaderParameters)
            && QueryStringParameters.ValueEquals(other.QueryStringParameters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PathParameterValues);
        hash.AddValue(HeaderParameters);
        hash.AddValue(QueryStringParameters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
