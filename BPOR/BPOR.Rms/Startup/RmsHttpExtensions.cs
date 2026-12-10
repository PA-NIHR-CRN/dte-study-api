using System.Text;
using Dte.Common.Authentication;
using Polly;
using Polly.Extensions.Http;

namespace BPOR.Rms.Startup;

public static class RmsHttpExtensions
{
    /// <summary>
    /// This is a modification of the existing AddHttpClientWithRetry rmethod in Dte.Common such that the logger
    /// is resolved from the service container rather than being required at the point of registration.
    /// </summary>
    public static IServiceCollection AddHttpClientWithRetry<TInterface, TImplementation>(this IServiceCollection services, ClientSettings clientSettings, int retryCount, string logCategoryName)
        where TInterface : class where TImplementation : class, TInterface
    {
        services.AddHttpClient<TInterface, TImplementation>(c =>
            {
                c.BaseAddress = new Uri(clientSettings.BaseUrl);
                c.Timeout = clientSettings.DefaultTimeout;

                if (string.IsNullOrWhiteSpace(clientSettings.UserName) || string.IsNullOrWhiteSpace(clientSettings.Password))
                {
                    return;
                }

                var authString = "Basic " + Convert.ToBase64String(Encoding.GetEncoding("ISO-8859-1").GetBytes(clientSettings.UserName + ":" + clientSettings.Password));
                c.DefaultRequestHeaders.Add("Authorization", authString);
            })
            .AddPolicyHandler((serviceProvider, _) => HttpPolicyExtensions
                .HandleTransientHttpError()
                .WaitAndRetryAsync(retryCount, x => x * TimeSpan.FromSeconds(2), (result, timeSpan, count, context) =>
                {
                    var logger = serviceProvider.GetRequiredService<ILoggerFactory>().CreateLogger(logCategoryName);
                    logger.LogWarning(
                        $"HTTP Error calling: {clientSettings.BaseUrl} ({result?.Result?.StatusCode}: Error:{result?.Exception?.Message}) - Retrying: {count}/{retryCount} - waiting {timeSpan.TotalSeconds} seconds");
                }));

        return services;
    }
}