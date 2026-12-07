using System.Text.Json.Serialization;
using AmazonEventbridgePipes.Core.Models;

namespace AmazonEventbridgePipes.Models;

public record PipeTargetParameters
{
    /// <summary>
    /// Valid JSON text passed to the target. In this case, nothing from the event itself is passed to the target. For more information, see The JavaScript Object Notation (JSON) Data Interchange Format. To remove an input template, specify an empty string.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InputTemplate")]
    public string? InputTemplate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LambdaFunctionParameters")]
    public PipeTargetLambdaFunctionParameters? LambdaFunctionParameters { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StepFunctionStateMachineParameters")]
    public PipeTargetStateMachineParameters? StepFunctionStateMachineParameters { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KinesisStreamParameters")]
    public PipeTargetKinesisStreamParameters? KinesisStreamParameters { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EcsTaskParameters")]
    public PipeTargetEcsTaskParameters? EcsTaskParameters { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BatchJobParameters")]
    public PipeTargetBatchJobParameters? BatchJobParameters { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SqsQueueParameters")]
    public PipeTargetSqsQueueParameters? SqsQueueParameters { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HttpParameters")]
    public PipeTargetHttpParameters? HttpParameters { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RedshiftDataParameters")]
    public PipeTargetRedshiftDataParameters? RedshiftDataParameters { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SageMakerPipelineParameters")]
    public PipeTargetSageMakerPipelineParameters? SageMakerPipelineParameters { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventBridgeEventBusParameters")]
    public PipeTargetEventBridgeEventBusParameters? EventBridgeEventBusParameters { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CloudWatchLogsParameters")]
    public PipeTargetCloudWatchLogsParameters? CloudWatchLogsParameters { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimestreamParameters")]
    public PipeTargetTimestreamParameters? TimestreamParameters { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
