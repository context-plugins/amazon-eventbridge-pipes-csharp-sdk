using System;
using System.Text.Json.Serialization;
using AmazonEventbridgePipes.Core.Models;

namespace AmazonEventbridgePipes.Models;

public record S3LogDestinationParameters
{
    /// <summary>
    /// Specifies the name of the Amazon S3 bucket to which EventBridge delivers the log records for the pipe.
    /// </summary>
    [JsonPropertyName("BucketName")]
    public required string BucketName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies the Amazon Web Services account that owns the Amazon S3 bucket to which EventBridge delivers the log records for the pipe.
    /// </summary>
    [JsonPropertyName("BucketOwner")]
    public required string BucketOwner
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// How EventBridge should format the log records. EventBridge currently only supports json formatting.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutputFormat")]
    public string? OutputFormat { get; init; }

    /// <summary>
    /// Specifies any prefix text with which to begin Amazon S3 log object names. You can use prefixes to organize the data that you store in Amazon S3 buckets. A prefix is a string of characters at the beginning of the object key name. A prefix can be any length, subject to the maximum length of the object key name (1,024 bytes). For more information, see Organizing objects using prefixes in the Amazon Simple Storage Service User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Prefix")]
    public string? Prefix { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
