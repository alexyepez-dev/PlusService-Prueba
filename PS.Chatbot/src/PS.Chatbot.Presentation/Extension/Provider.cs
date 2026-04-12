using Microsoft.Extensions.DependencyInjection;
using PS.Chatbot.Application.Modules.External.Service;

namespace PS.Chatbot.Presentation.Extension;

public static class Provider
{
    public static IServiceCollection AddHttpClientConfiguration(this IServiceCollection services)
    {
        services.AddHttpClient<CommunicationExternalService>(
            client => client.BaseAddress = new Uri("https://localhost:7147")
        );

        return services;
    }
}