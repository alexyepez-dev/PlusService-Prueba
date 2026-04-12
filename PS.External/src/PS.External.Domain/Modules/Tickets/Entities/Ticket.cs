using PS.External.Domain.Modules.Tickets.Enums;

namespace PS.External.Domain.Modules.Tickets.Entities;

public sealed record Ticket(
    string TicketId,
    string Name,
    string Email,
    string Description,
    TicketStatus Status,
    DateTime CreatedAt
);