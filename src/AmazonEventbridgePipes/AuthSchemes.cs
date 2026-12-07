using AmazonEventbridgePipes.Core;
using AmazonEventbridgePipes.Core.Authentication;
using AmazonEventbridgePipes.Core.Authentication.ApiKey;

namespace AmazonEventbridgePipes;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonEventbridgePipesClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_EVENTBRIDGE_PIPES_SIGV4"));
    }
}
