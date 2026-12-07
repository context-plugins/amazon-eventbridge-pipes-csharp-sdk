using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEventbridgePipes.Core.Extensions;
using AmazonEventbridgePipes.Core.Models;

namespace AmazonEventbridgePipes.Models;

public record V1PipesRequest
{
    /// <summary>
    /// A description of the pipe.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The state the pipe should be in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DesiredState")]
    public string? DesiredState { get; init; }

    /// <summary>
    /// The ARN of the source resource.
    /// </summary>
    [JsonPropertyName("Source")]
    public required string Source
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceParameters")]
    public PipeSourceParameters? SourceParameters { get; init; }

    /// <summary>
    /// The ARN of the enrichment resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Enrichment")]
    public string? Enrichment { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnrichmentParameters")]
    public PipeEnrichmentParameters? EnrichmentParameters { get; init; }

    /// <summary>
    /// The ARN of the target resource.
    /// </summary>
    [JsonPropertyName("Target")]
    public required string Target
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetParameters")]
    public PipeTargetParameters? TargetParameters { get; init; }

    /// <summary>
    /// The ARN of the role that allows the pipe to send data to the target.
    /// </summary>
    [JsonPropertyName("RoleArn")]
    public required string RoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of key-value pairs to associate with the pipe.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogConfiguration")]
    public PipeLogConfigurationParameters? LogConfiguration { get; init; }

    /// <summary>
    /// The identifier of the KMS customer managed key for EventBridge to use, if you choose to use a customer managed key to encrypt pipe data. The identifier can be the key Amazon Resource Name (ARN), KeyId, key alias, or key alias ARN. If you do not specify a customer managed key identifier, EventBridge uses an Amazon Web Services owned key to encrypt pipe data. For more information, see Managing keys in the Key Management Service Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KmsKeyIdentifier")]
    public string? KmsKeyIdentifier { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V1PipesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Description.ValueEquals(other.Description)
            && DesiredState.ValueEquals(other.DesiredState)
            && Source.ValueEquals(other.Source)
            && SourceParameters.ValueEquals(other.SourceParameters)
            && Enrichment.ValueEquals(other.Enrichment)
            && EnrichmentParameters.ValueEquals(other.EnrichmentParameters)
            && Target.ValueEquals(other.Target)
            && TargetParameters.ValueEquals(other.TargetParameters)
            && RoleArn.ValueEquals(other.RoleArn)
            && Tags.ValueEquals(other.Tags)
            && LogConfiguration.ValueEquals(other.LogConfiguration)
            && KmsKeyIdentifier.ValueEquals(other.KmsKeyIdentifier)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Description);
        hash.AddValue(DesiredState);
        hash.AddValue(Source);
        hash.AddValue(SourceParameters);
        hash.AddValue(Enrichment);
        hash.AddValue(EnrichmentParameters);
        hash.AddValue(Target);
        hash.AddValue(TargetParameters);
        hash.AddValue(RoleArn);
        hash.AddValue(Tags);
        hash.AddValue(LogConfiguration);
        hash.AddValue(KmsKeyIdentifier);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
