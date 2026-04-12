namespace PS.External.Application.Modules.Tickets.DTOs;

public sealed record CreateTicketDto(
    string Name,
    string Email,
    string Description
);