using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace SportsOptions.KalshiClient;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddKalshiClient(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<KalshiClientOptions>(configuration.GetSection(KalshiClientOptions.SectionName));

        var options = new KalshiClientOptions();
        configuration.GetSection(KalshiClientOptions.SectionName).Bind(options);

        services.AddHttpClient<IKalshiApiClient, KalshiApiClient>(client =>
        {
            client.BaseAddress = new Uri(options.BaseUrl);
            client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
            client.DefaultRequestHeaders.Accept.Add(
                new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
        });

        return services;
    }
}
