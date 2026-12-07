using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEventbridgePipes.Core.Extensions;
using AmazonEventbridgePipes.Core.Models;

namespace AmazonEventbridgePipes.Models;

public record EcsTaskOverride
{
    /// <summary>
    /// One or more container overrides that are sent to a task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContainerOverrides")]
    public IReadOnlyList<EcsContainerOverride>? ContainerOverrides { get; init; }

    /// <summary>
    /// The cpu override for the task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Cpu")]
    public string? Cpu { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EphemeralStorage")]
    public EcsEphemeralStorage? EphemeralStorage { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the task execution IAM role override for the task. For more information, see Amazon ECS task execution IAM role in the Amazon Elastic Container Service Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExecutionRoleArn")]
    public string? ExecutionRoleArn { get; init; }

    /// <summary>
    /// The Elastic Inference accelerator override for the task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InferenceAcceleratorOverrides")]
    public IReadOnlyList<EcsInferenceAcceleratorOverride>? InferenceAcceleratorOverrides { get; init; }

    /// <summary>
    /// The memory override for the task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Memory")]
    public string? Memory { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM role that containers in this task can assume. All containers in this task are granted the permissions that are specified in this role. For more information, see IAM Role for Tasks in the Amazon Elastic Container Service Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TaskRoleArn")]
    public string? TaskRoleArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EcsTaskOverride? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ContainerOverrides.ValueEquals(other.ContainerOverrides)
            && Cpu.ValueEquals(other.Cpu)
            && EphemeralStorage.ValueEquals(other.EphemeralStorage)
            && ExecutionRoleArn.ValueEquals(other.ExecutionRoleArn)
            && InferenceAcceleratorOverrides.ValueEquals(other.InferenceAcceleratorOverrides)
            && Memory.ValueEquals(other.Memory)
            && TaskRoleArn.ValueEquals(other.TaskRoleArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ContainerOverrides);
        hash.AddValue(Cpu);
        hash.AddValue(EphemeralStorage);
        hash.AddValue(ExecutionRoleArn);
        hash.AddValue(InferenceAcceleratorOverrides);
        hash.AddValue(Memory);
        hash.AddValue(TaskRoleArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
