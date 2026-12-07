using System;
using System.Net.Http;
using System.Threading;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;

namespace AmazonEventbridgePipes;

public static class ServiceCollectionExtensions
{
    public const string HttpClientName = nameof(AmazonEventbridgePipesClient);

    extension(IServiceCollection services)
    {
        public IHttpClientBuilder AddAmazonEventbridgePipesClient(Action<AmazonEventbridgePipesClientOptions>? configure = null)
        {
            var httpClientBuilder = services.AddHttpClient(HttpClientName)
                .ConfigureHttpClient(static httpClient => httpClient.Timeout = Timeout.InfiniteTimeSpan)
                .SetHandlerLifetime(Timeout.InfiniteTimeSpan);
            services.TryAddSingleton(sp =>
            {
                var options = new AmazonEventbridgePipesClientOptions
                {
                    TimeProvider = sp.GetService<TimeProvider>() ?? TimeProvider.System,
                };
                configure?.Invoke(options);
                options.Logging =
                    options.Logging with
                    {
                        LoggerFactory = options.Logging.LoggerFactory ?? sp.GetService<ILoggerFactory>()
                    };
                var httpClient = sp.GetRequiredService<IHttpClientFactory>().CreateClient(HttpClientName);
                return new AmazonEventbridgePipesClient(httpClient, options);
            });
            return httpClientBuilder;
        }
    }
}
