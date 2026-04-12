using Microsoft.Extensions.DependencyInjection;
using PS.External.Application.Modules.Authentication.Interfaces;
using PS.External.Application.Modules.Authentication.Services;
using PS.External.Application.Modules.Authentication.UseCases;
using PS.External.Application.Modules.Tickets.Interfaces;
using PS.External.Application.Modules.Tickets.Services;
using PS.External.Application.Modules.Tickets.UseCases;

namespace PS.External.Application.Extension;

public static class Provider
{
    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddSingleton<IAuthService, AuthService>();
        services.AddSingleton<ITicketService, TicketService>();

        return services;
    }

    public static IServiceCollection AddUseCases(this IServiceCollection services)
    {
        services.AddSingleton<IAuthUseCase, AuthUseCase>();
        services.AddSingleton<ITicketUseCase, TicketUseCase>();

        return services;
    }
}