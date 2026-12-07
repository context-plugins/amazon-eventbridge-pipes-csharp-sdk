using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEventbridgePipes.Core.Extensions;
using AmazonEventbridgePipes.Core.Models;

namespace AmazonEventbridgePipes.Models;

public record SelfManagedKafkaAccessConfigurationVpc
{
    /// <summary>
    /// Specifies the subnets associated with the stream. These subnets must all be in the same VPC. You can specify as many as 16 subnets.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Subnets")]
    public IReadOnlyList<string>? Subnets { get; init; }

    /// <summary>
    /// Specifies the security groups associated with the stream. These security groups must all be in the same VPC. You can specify as many as five security groups.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroup")]
    public IReadOnlyList<string>? SecurityGroup { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SelfManagedKafkaAccessConfigurationVpc? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Subnets.ValueEquals(other.Subnets)
            && SecurityGroup.ValueEquals(other.SecurityGroup)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Subnets);
        hash.AddValue(SecurityGroup);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
