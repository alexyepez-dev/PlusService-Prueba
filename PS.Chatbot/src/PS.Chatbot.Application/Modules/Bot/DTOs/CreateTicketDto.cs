namespace PS.Chatbot.Application.Modules.Bot.DTOs;

public sealed record CreateTicketDto(
    string Name,
    string Email,
    string Description
);