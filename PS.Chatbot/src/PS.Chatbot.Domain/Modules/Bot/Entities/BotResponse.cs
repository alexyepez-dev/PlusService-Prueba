namespace PS.Chatbot.Domain.Modules.Bot.Entities;

public sealed record BotResponse(
    string ConversationId,
    string Text
);