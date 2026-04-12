using PS.External.Application.Modules.Tickets.DTOs;
using PS.External.Domain.Modules.Tickets.Entities;

namespace PS.External.Application.Modules.Tickets.Interfaces;

public interface ITicketService
{
    string GenerateTicket(string accessToken, CreateTicketDto dto);
    Ticket ObtainTicket(string accessToken, ObtainTicketDto dto);
}