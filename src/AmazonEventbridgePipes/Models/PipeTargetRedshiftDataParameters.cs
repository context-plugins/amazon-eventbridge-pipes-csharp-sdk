using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEventbridgePipes.Core.Extensions;
using AmazonEventbridgePipes.Core.Models;

namespace AmazonEventbridgePipes.Models;

public record PipeTargetRedshiftDataParameters
{
    /// <summary>
    /// The name or ARN of the secret that enables access to the database. Required when authenticating using Secrets Manager.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecretManagerArn")]
    public string? SecretManagerArn { get; init; }

    /// <summary>
    /// The name of the database. Required when authenticating using temporary credentials.
    /// </summary>
    [JsonPropertyName("Database")]
    public required string Database
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The database user name. Required when authenticating using temporary credentials.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DbUser")]
    public string? DbUser { get; init; }

    /// <summary>
    /// The name of the SQL statement. You can name the SQL statement when you create it to identify the query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatementName")]
    public string? StatementName { get; init; }

    /// <summary>
    /// Indicates whether to send an event back to EventBridge after the SQL statement runs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WithEvent")]
    public bool? WithEvent { get; init; }

    /// <summary>
    /// The SQL statement text to run.
    /// </summary>
    [JsonPropertyName("Sqls")]
    public required IReadOnlyList<string> Sqls
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PipeTargetRedshiftDataParameters? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SecretManagerArn.ValueEquals(other.SecretManagerArn)
            && Database.ValueEquals(other.Database)
            && DbUser.ValueEquals(other.DbUser)
            && StatementName.ValueEquals(other.StatementName)
            && WithEvent.ValueEquals(other.WithEvent)
            && Sqls.ValueEquals(other.Sqls)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SecretManagerArn);
        hash.AddValue(Database);
        hash.AddValue(DbUser);
        hash.AddValue(StatementName);
        hash.AddValue(WithEvent);
        hash.AddValue(Sqls);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
