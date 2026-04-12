namespace PS.Chatbot.Domain.Modules.Messages.Entities;

public sealed record UserMessage(
    string? ConversationId = null,
    string? Text = null
);