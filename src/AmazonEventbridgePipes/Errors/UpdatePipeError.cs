using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonEventbridgePipes.Core.ErrorResponse;
using AmazonEventbridgePipes.Core.Models;
using AmazonEventbridgePipes.Models;

namespace AmazonEventbridgePipes.Errors;

public sealed class UpdatePipeError : ApiError
{
    private readonly Optional<ConflictException> _conflictExceptionValue;

    private readonly Optional<InternalException> _internalExceptionValue;

    private readonly Optional<NotFoundException> _notFoundExceptionValue;

    private readonly Optional<ThrottlingException> _throttlingExceptionValue;

    private readonly Optional<ValidationExceptionModel> _validationExceptionModelValue;

    private UpdatePipeError(Optional<ConflictException> conflictExceptionValue,
        Optional<InternalException> internalExceptionValue,
        Optional<NotFoundException> notFoundExceptionValue,
        Optional<ThrottlingException> throttlingExceptionValue,
        Optional<ValidationExceptionModel> validationExceptionModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _conflictExceptionValue = conflictExceptionValue;
        _internalExceptionValue = internalExceptionValue;
        _notFoundExceptionValue = notFoundExceptionValue;
        _throttlingExceptionValue = throttlingExceptionValue;
        _validationExceptionModelValue = validationExceptionModelValue;
    }

    private static UpdatePipeError AsConflictException(ConflictException value) =>
        new(Optional<ConflictException>.Some(value), default, default, default, default, default);

    private static UpdatePipeError AsInternalException(InternalException value) =>
        new(default, Optional<InternalException>.Some(value), default, default, default, default);

    private static UpdatePipeError AsNotFoundException(NotFoundException value) =>
        new(default, default, Optional<NotFoundException>.Some(value), default, default, default);

    private static UpdatePipeError AsThrottlingException(ThrottlingException value) =>
        new(default, default, default, Optional<ThrottlingException>.Some(value), default, default);

    private static UpdatePipeError AsValidationExceptionModel(ValidationExceptionModel value) =>
        new(default, default, default, default, Optional<ValidationExceptionModel>.Some(value), default);

    private static UpdatePipeError AsFallback(RawError value) =>
        new(default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetConflictException([NotNullWhen(true)] out ConflictException? value) =>
        _conflictExceptionValue.TryGetValue(out value);

    public bool TryGetInternalException([NotNullWhen(true)] out InternalException? value) =>
        _internalExceptionValue.TryGetValue(out value);

    public bool TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value) =>
        _notFoundExceptionValue.TryGetValue(out value);

    public bool TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value) =>
        _throttlingExceptionValue.TryGetValue(out value);

    public bool TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value) =>
        _validationExceptionModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ConflictException, TResult> onConflictException,
        Func<InternalException, TResult> onInternalException,
        Func<NotFoundException, TResult> onNotFoundException,
        Func<ThrottlingException, TResult> onThrottlingException,
        Func<ValidationExceptionModel, TResult> onValidationExceptionModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetConflictException(out var conflictExceptionValue) => onConflictException(
                conflictExceptionValue),
            _ when TryGetInternalException(out var internalExceptionValue) => onInternalException(
                internalExceptionValue),
            _ when TryGetNotFoundException(out var notFoundExceptionValue) => onNotFoundException(
                notFoundExceptionValue),
            _ when TryGetThrottlingException(out var throttlingExceptionValue) => onThrottlingException(
                throttlingExceptionValue),
            _ when TryGetValidationExceptionModel(out var validationExceptionModelValue) => onValidationExceptionModel(
                validationExceptionModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UpdatePipeError)} holds no value.")
        };

    public void Match(Action<ConflictException> onConflictException,
        Action<InternalException> onInternalException,
        Action<NotFoundException> onNotFoundException,
        Action<ThrottlingException> onThrottlingException,
        Action<ValidationExceptionModel> onValidationExceptionModel,
        Action<RawError> otherwise)
    {
        if (TryGetConflictException(out var conflictExceptionValue)) onConflictException(conflictExceptionValue);
        else if (TryGetInternalException(out var internalExceptionValue)) onInternalException(internalExceptionValue);
        else if (TryGetNotFoundException(out var notFoundExceptionValue)) onNotFoundException(notFoundExceptionValue);
        else if (TryGetThrottlingException(out var throttlingExceptionValue)) onThrottlingException(
            throttlingExceptionValue);
        else if (TryGetValidationExceptionModel(out var validationExceptionModelValue)) onValidationExceptionModel(
            validationExceptionModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UpdatePipeError)} holds no value.");
    }

    private static Task<UpdatePipeError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ValidationExceptionModel>().As(AsValidationExceptionModel),
            404 => response.Json<NotFoundException>().As(AsNotFoundException),
            409 => response.Json<ConflictException>().As(AsConflictException),
            429 => response.Json<ThrottlingException>().As(AsThrottlingException),
            500 => response.Json<InternalException>().As(AsInternalException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdatePipeError> Response { get; } = new(Create);
}
