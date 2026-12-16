<!-- Generated file — do not edit; regenerated with the SDK. -->

# Tags — operations

Accessor: `client.Tags` · Source: `src/AmazonEventbridgePipes/Api/Tags.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListTagsForResource

- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `ListTagsForResourceResponse`
- **Result**: `Task<ApiResult<ListTagsForResourceResponse, ListTagsForResourceError>> ListTagsForResourceAsResult(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTagsForResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceRequest` | `src/AmazonEventbridgePipes/Requests/Tags/ListTagsForResourceRequest.cs` |
| `ListTagsForResourceResponse` | `src/AmazonEventbridgePipes/Models/ListTagsForResourceResponse.cs` |
| `ListTagsForResourceError` | `src/AmazonEventbridgePipes/Errors/ListTagsForResourceError.cs` |
| `ValidationExceptionModel` | `src/AmazonEventbridgePipes/Models/ValidationExceptionModel.cs` |
| `NotFoundException` | `src/AmazonEventbridgePipes/Models/NotFoundException.cs` |
| `InternalException` | `src/AmazonEventbridgePipes/Models/InternalException.cs` |

### TagResource

- **Auth**: `options.Sigv4`
- **Signature**: `TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, TagResourceError>> TagResourceAsResult(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceRequest` | `src/AmazonEventbridgePipes/Requests/Tags/TagResourceRequest.cs` |
| `TagsRequest` | `src/AmazonEventbridgePipes/Models/TagsRequest.cs` |
| `TagResourceError` | `src/AmazonEventbridgePipes/Errors/TagResourceError.cs` |
| `ValidationExceptionModel` | `src/AmazonEventbridgePipes/Models/ValidationExceptionModel.cs` |
| `NotFoundException` | `src/AmazonEventbridgePipes/Models/NotFoundException.cs` |
| `InternalException` | `src/AmazonEventbridgePipes/Models/InternalException.cs` |

### UntagResource

- **Auth**: `options.Sigv4`
- **Signature**: `UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`, `TagKeys`
- **Query params (wire ← C#)**: `tagKeys` ← `TagKeys`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UntagResourceError>> UntagResourceAsResult(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UntagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResourceRequest` | `src/AmazonEventbridgePipes/Requests/Tags/UntagResourceRequest.cs` |
| `UntagResourceError` | `src/AmazonEventbridgePipes/Errors/UntagResourceError.cs` |
| `ValidationExceptionModel` | `src/AmazonEventbridgePipes/Models/ValidationExceptionModel.cs` |
| `NotFoundException` | `src/AmazonEventbridgePipes/Models/NotFoundException.cs` |
| `InternalException` | `src/AmazonEventbridgePipes/Models/InternalException.cs` |

