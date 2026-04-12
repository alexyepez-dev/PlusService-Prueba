using PS.Chatbot.Domain.Modules.Bot.Entities;

namespace PS.Chatbot.Application.Modules.Bot.Interfaces;

public interface IBotUseCase
{
    BotResponse CancelFlow(string conversationId);
    BotResponse StartFlow(string conversationId);
    Task<BotResponse> CheckTicketStatus(
        string conversationId,
        string ticketId
    );
    BotResponse RequestingNameFlow(
        string conversationId,
        string message
    );
    BotResponse RequestingEmailFlow(
        string conversationId,
        string message
    );
    BotResponse RequestingDescriptionFlow(
        string conversationId,
        string message
    );
    Task<BotResponse> RequestingConfirmationFlow(
        string conversationId,
        string message
    );
}