using System.Collections.Concurrent;
using PS.External.Application.Modules.Authentication.Interfaces;
using PS.External.Application.Modules.Tickets.DTOs;
using PS.External.Application.Modules.Tickets.Interfaces;
using PS.External.Common.Constants;
using PS.External.Common.Exceptions;
using PS.External.Domain.Modules.Tickets.Entities;

namespace PS.External.Application.Modules.Tickets.Services;

internal sealed class TicketService(
    IAuthService authService,
    ITicketUseCase useCase
) : ITicketService
{
    private readonly ConcurrentDictionary<string, Ticket> ticketStore = new();

    public string GenerateTicket(string accessToken, CreateTicketDto dto)
    {
        if (!authService.VerifyToken(accessToken))
            throw new UnauthorizedException(Errors.INVALID_OR_EXPIRED_TOKEN);

        var newTicket = useCase.CreateTicket(dto);
        var ticketId = useCase.ObtainTicketId(newTicket);

        ticketStore[ticketId] = newTicket;
        return ticketId;
    }

    public Ticket ObtainTicket(string accessToken, ObtainTicketDto dto)
    {
        if (!authService.VerifyToken(accessToken))
            throw new UnauthorizedException(Errors.INVALID_OR_EXPIRED_TOKEN);

        if (!ticketStore.TryGetValue(dto.TicketId, out var ticket))
            throw new NotFoundException(Errors.RESOURCE_NOT_FOUND);

        return ticket;
    }
}