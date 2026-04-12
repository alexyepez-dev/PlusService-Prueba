using PS.External.Application.Modules.Tickets.DTOs;
using PS.External.Application.Modules.Tickets.Interfaces;
using PS.External.Common.Constants;
using PS.External.Common.Utilities;
using PS.External.Domain.Modules.Tickets.Entities;
using PS.External.Domain.Modules.Tickets.Enums;

namespace PS.External.Application.Modules.Tickets.UseCases;

internal sealed class TicketUseCase : ITicketUseCase
{
    public Ticket CreateTicket(CreateTicketDto dto)
        => new(
            TicketId: Identifier.Generate(Prefixes.TICKET),
            Name: dto.Name,
            Email: dto.Email,
            Description: dto.Description,
            Status: TicketStatus.Open,
            CreatedAt: Security.CreateDate()
        );

    public string ObtainTicketId(Ticket ticket)
        => ticket.TicketId;
}