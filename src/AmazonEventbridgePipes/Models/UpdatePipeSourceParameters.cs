using System.Text.Json.Serialization;
using AmazonEventbridgePipes.Core.Models;

namespace AmazonEventbridgePipes.Models;

public record UpdatePipeSourceParameters
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FilterCriteria")]
    public FilterCriteria? FilterCriteria { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KinesisStreamParameters")]
    public UpdatePipeSourceKinesisStreamParameters? KinesisStreamParameters { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DynamoDBStreamParameters")]
    public UpdatePipeSourceDynamoDbStreamParameters? DynamoDbStreamParameters { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SqsQueueParameters")]
    public UpdatePipeSourceSqsQueueParameters? SqsQueueParameters { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActiveMQBrokerParameters")]
    public UpdatePipeSourceActiveMqBrokerParameters? ActiveMqBrokerParameters { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RabbitMQBrokerParameters")]
    public UpdatePipeSourceRabbitMqBrokerParameters? RabbitMqBrokerParameters { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ManagedStreamingKafkaParameters")]
    public UpdatePipeSourceManagedStreamingKafkaParameters? ManagedStreamingKafkaParameters { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SelfManagedKafkaParameters")]
    public UpdatePipeSourceSelfManagedKafkaParameters? SelfManagedKafkaParameters { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
