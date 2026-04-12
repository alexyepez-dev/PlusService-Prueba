using PS.External.Application.Modules.Tickets.DTOs;
using PS.External.Domain.Modules.Tickets.Entities;

namespace PS.External.Application.Modules.Tickets.Interfaces;

public interface ITicketUseCase
{
    Ticket CreateTicket(CreateTicketDto dto);
    string ObtainTicketId(Ticket ticket);
}