using System.Net.Http;

namespace AmazonEventbridgePipes.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
