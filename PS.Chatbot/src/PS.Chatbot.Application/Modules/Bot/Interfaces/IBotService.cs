using PS.Chatbot.Domain.Modules.Bot.Entities;

namespace PS.Chatbot.Application.Modules.Bot.Interfaces;

public interface IBotService
{
    Task<BotResponse> ProcessMessage(
        string conversationId,
        string text
    );
}