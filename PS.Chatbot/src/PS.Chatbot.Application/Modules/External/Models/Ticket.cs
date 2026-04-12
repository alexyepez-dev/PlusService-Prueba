namespace PS.Chatbot.Application.Modules.External.Models;

public sealed record Ticket(
    string TicketId,
    string Name,
    string Email,
    string Description,
    string Status,
    DateTime CreatedAt
);