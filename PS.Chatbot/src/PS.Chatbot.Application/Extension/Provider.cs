using Microsoft.Extensions.DependencyInjection;
using PS.Chatbot.Application.Modules.Bot.Interfaces;
using PS.Chatbot.Application.Modules.Bot.Services;
using PS.Chatbot.Application.Modules.Bot.UseCases;
using PS.Chatbot.Application.Modules.Conversation.Interfaces;
using PS.Chatbot.Application.Modules.Conversation.Service;
using PS.Chatbot.Application.Modules.External.Service;

namespace PS.Chatbot.Application.Extension;

public static class Provider
{
    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddSingleton<IConversationService, ConversationService>();
        services.AddSingleton<IBotService, BotService>();
        return services;
    }

    public static IServiceCollection AddUseCases(this IServiceCollection services)
    {
        services.AddSingleton<IBotUseCase, BotUseCase>();

        return services;
    }
}