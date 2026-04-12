using Microsoft.AspNetCore.Mvc;
using PS.External.Application.Modules.Tickets.DTOs;
using PS.External.Application.Modules.Tickets.Interfaces;
using PS.External.Presentation.Abstractions;

namespace PS.External.Presentation.Controllers.Tickets;

[Route("api/tickets")]
public class TicketController(
    ITicketService service
) : ApiController
{
    [HttpPost]
    public IActionResult CreateTicket(
        [FromHeader(Name = "Authorization")] string authHeader,
        [FromBody] CreateTicketDto dto
    )
    {
        VerifyAuthHeader(authHeader);
        var token = ExtractToken(authHeader);

        return Ok(
            service.GenerateTicket(token, dto)
        );
    }

    [HttpGet]
    public IActionResult ObtainTicket(
        [FromHeader(Name = "Authorization")] string authHeader,
        [FromQuery] ObtainTicketDto dto
    )
    {
        VerifyAuthHeader(authHeader);
        var token = ExtractToken(authHeader);

        var response = service.ObtainTicket(token, dto);

        return Ok(
            new
            {
                response.TicketId,
                response.Name,
                response.Email,
                response.Description,
                status = $"{response.Status}",
                response.CreatedAt
            }
        );
    }
}