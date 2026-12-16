<!-- Generated file — do not edit; regenerated with the SDK. -->

# Pipes — operations

Accessor: `client.Pipes` · Source: `src/AmazonEventbridgePipes/Api/Pipes.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreatePipe

- **Auth**: `options.Sigv4`
- **Signature**: `CreatePipe(CreatePipeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `CreatePipeResponse`
- **Result**: `Task<ApiResult<CreatePipeResponse, CreatePipeError>> CreatePipeAsResult(CreatePipeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreatePipeError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePipeRequest` | `src/AmazonEventbridgePipes/Requests/Pipes/CreatePipeRequest.cs` |
| `V1PipesRequest` | `src/AmazonEventbridgePipes/Models/V1PipesRequest.cs` |
| `CreatePipeResponse` | `src/AmazonEventbridgePipes/Models/CreatePipeResponse.cs` |
| `CreatePipeError` | `src/AmazonEventbridgePipes/Errors/CreatePipeError.cs` |
| `ValidationExceptionModel` | `src/AmazonEventbridgePipes/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonEventbridgePipes/Models/ServiceQuotaExceededException.cs` |
| `NotFoundException` | `src/AmazonEventbridgePipes/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonEventbridgePipes/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonEventbridgePipes/Models/ThrottlingException.cs` |
| `InternalException` | `src/AmazonEventbridgePipes/Models/InternalException.cs` |

### DeletePipe

- **Auth**: `options.Sigv4`
- **Signature**: `DeletePipe(DeletePipeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `DeletePipeResponse`
- **Result**: `Task<ApiResult<DeletePipeResponse, DeletePipeError>> DeletePipeAsResult(DeletePipeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeletePipeError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeletePipeRequest` | `src/AmazonEventbridgePipes/Requests/Pipes/DeletePipeRequest.cs` |
| `DeletePipeResponse` | `src/AmazonEventbridgePipes/Models/DeletePipeResponse.cs` |
| `DeletePipeError` | `src/AmazonEventbridgePipes/Errors/DeletePipeError.cs` |
| `ValidationExceptionModel` | `src/AmazonEventbridgePipes/Models/ValidationExceptionModel.cs` |
| `NotFoundException` | `src/AmazonEventbridgePipes/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonEventbridgePipes/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonEventbridgePipes/Models/ThrottlingException.cs` |
| `InternalException` | `src/AmazonEventbridgePipes/Models/InternalException.cs` |

### DescribePipe

- **Auth**: `options.Sigv4`
- **Signature**: `DescribePipe(DescribePipeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `DescribePipeResponse`
- **Result**: `Task<ApiResult<DescribePipeResponse, DescribePipeError>> DescribePipeAsResult(DescribePipeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribePipeError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribePipeRequest` | `src/AmazonEventbridgePipes/Requests/Pipes/DescribePipeRequest.cs` |
| `DescribePipeResponse` | `src/AmazonEventbridgePipes/Models/DescribePipeResponse.cs` |
| `DescribePipeError` | `src/AmazonEventbridgePipes/Errors/DescribePipeError.cs` |
| `ValidationExceptionModel` | `src/AmazonEventbridgePipes/Models/ValidationExceptionModel.cs` |
| `NotFoundException` | `src/AmazonEventbridgePipes/Models/NotFoundException.cs` |
| `ThrottlingException` | `src/AmazonEventbridgePipes/Models/ThrottlingException.cs` |
| `InternalException` | `src/AmazonEventbridgePipes/Models/InternalException.cs` |

### ListPipes

- **Auth**: `options.Sigv4`
- **Signature**: `ListPipes(ListPipesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `NamePrefix` ← `NamePrefix`, `DesiredState` ← `DesiredState`, `CurrentState` ← `CurrentState`, `SourcePrefix` ← `SourcePrefix`, `TargetPrefix` ← `TargetPrefix`, `NextToken` ← `NextToken`, `Limit` ← `Limit`
- **Returns**: `ListPipesResponse`
- **Result**: `Task<ApiResult<ListPipesResponse, ListPipesError>> ListPipesAsResult(ListPipesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPipesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPipesRequest` | `src/AmazonEventbridgePipes/Requests/Pipes/ListPipesRequest.cs` |
| `ListPipesResponse` | `src/AmazonEventbridgePipes/Models/ListPipesResponse.cs` |
| `ListPipesError` | `src/AmazonEventbridgePipes/Errors/ListPipesError.cs` |
| `ValidationExceptionModel` | `src/AmazonEventbridgePipes/Models/ValidationExceptionModel.cs` |
| `ThrottlingException` | `src/AmazonEventbridgePipes/Models/ThrottlingException.cs` |
| `InternalException` | `src/AmazonEventbridgePipes/Models/InternalException.cs` |

### StartPipe

- **Auth**: `options.Sigv4`
- **Signature**: `StartPipe(StartPipeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `StartPipeResponse`
- **Result**: `Task<ApiResult<StartPipeResponse, StartPipeError>> StartPipeAsResult(StartPipeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartPipeError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartPipeRequest` | `src/AmazonEventbridgePipes/Requests/Pipes/StartPipeRequest.cs` |
| `StartPipeResponse` | `src/AmazonEventbridgePipes/Models/StartPipeResponse.cs` |
| `StartPipeError` | `src/AmazonEventbridgePipes/Errors/StartPipeError.cs` |
| `ValidationExceptionModel` | `src/AmazonEventbridgePipes/Models/ValidationExceptionModel.cs` |
| `NotFoundException` | `src/AmazonEventbridgePipes/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonEventbridgePipes/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonEventbridgePipes/Models/ThrottlingException.cs` |
| `InternalException` | `src/AmazonEventbridgePipes/Models/InternalException.cs` |

### StopPipe

- **Auth**: `options.Sigv4`
- **Signature**: `StopPipe(StopPipeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `StopPipeResponse`
- **Result**: `Task<ApiResult<StopPipeResponse, StopPipeError>> StopPipeAsResult(StopPipeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StopPipeError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopPipeRequest` | `src/AmazonEventbridgePipes/Requests/Pipes/StopPipeRequest.cs` |
| `StopPipeResponse` | `src/AmazonEventbridgePipes/Models/StopPipeResponse.cs` |
| `StopPipeError` | `src/AmazonEventbridgePipes/Errors/StopPipeError.cs` |
| `ValidationExceptionModel` | `src/AmazonEventbridgePipes/Models/ValidationExceptionModel.cs` |
| `NotFoundException` | `src/AmazonEventbridgePipes/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonEventbridgePipes/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonEventbridgePipes/Models/ThrottlingException.cs` |
| `InternalException` | `src/AmazonEventbridgePipes/Models/InternalException.cs` |

### UpdatePipe

- **Auth**: `options.Sigv4`
- **Signature**: `UpdatePipe(UpdatePipeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `UpdatePipeResponse`
- **Result**: `Task<ApiResult<UpdatePipeResponse, UpdatePipeError>> UpdatePipeAsResult(UpdatePipeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdatePipeError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdatePipeRequest` | `src/AmazonEventbridgePipes/Requests/Pipes/UpdatePipeRequest.cs` |
| `V1PipesRequestUpdatePipe` | `src/AmazonEventbridgePipes/Models/V1PipesRequestUpdatePipe.cs` |
| `UpdatePipeResponse` | `src/AmazonEventbridgePipes/Models/UpdatePipeResponse.cs` |
| `UpdatePipeError` | `src/AmazonEventbridgePipes/Errors/UpdatePipeError.cs` |
| `ValidationExceptionModel` | `src/AmazonEventbridgePipes/Models/ValidationExceptionModel.cs` |
| `NotFoundException` | `src/AmazonEventbridgePipes/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonEventbridgePipes/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonEventbridgePipes/Models/ThrottlingException.cs` |
| `InternalException` | `src/AmazonEventbridgePipes/Models/InternalException.cs` |

