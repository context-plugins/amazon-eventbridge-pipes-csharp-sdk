using System.Text.Json.Serialization;
using AmazonEventbridgePipes.Core.Models;

namespace AmazonEventbridgePipes.Models;

public record PipeSourceParameters
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FilterCriteria")]
    public FilterCriteria? FilterCriteria { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KinesisStreamParameters")]
    public PipeSourceKinesisStreamParameters? KinesisStreamParameters { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DynamoDBStreamParameters")]
    public PipeSourceDynamoDbStreamParameters? DynamoDbStreamParameters { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SqsQueueParameters")]
    public PipeSourceSqsQueueParameters? SqsQueueParameters { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActiveMQBrokerParameters")]
    public PipeSourceActiveMqBrokerParameters? ActiveMqBrokerParameters { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RabbitMQBrokerParameters")]
    public PipeSourceRabbitMqBrokerParameters? RabbitMqBrokerParameters { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ManagedStreamingKafkaParameters")]
    public PipeSourceManagedStreamingKafkaParameters? ManagedStreamingKafkaParameters { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SelfManagedKafkaParameters")]
    public PipeSourceSelfManagedKafkaParameters? SelfManagedKafkaParameters { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
