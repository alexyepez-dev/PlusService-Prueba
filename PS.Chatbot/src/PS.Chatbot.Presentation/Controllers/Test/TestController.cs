using Microsoft.AspNetCore.Mvc;
using PS.Chatbot.Application.Modules.Bot.Interfaces;
using PS.Chatbot.Application.Modules.External.Service;
using PS.Chatbot.Domain.Modules.Messages.Entities;
using PS.Chatbot.Presentation.Abstractions;

namespace PS.Chatbot.Presentation.Controllers.Test;

[Route("api/test")]
public class TestController : ApiController
{
    [HttpPost]
    public async Task<IActionResult> ObtainToken([FromServices] CommunicationExternalService service)
    {
        return Ok(
            await service.ObtainToken()
        );
    }

    [HttpGet("{ticketId}")]
    public async Task<IActionResult> ObtainTicket([FromServices] CommunicationExternalService service, string ticketId)
    {
        return Ok(
            await service.ObtainTicket(ticketId)
       );
    }

    [HttpPost("message")]
    public async Task<IActionResult> SendMessage([FromBody] UserMessage payload, [FromServices] IBotService service)
    {
        var conversationId = payload.ConversationId ?? Guid.NewGuid().ToString();
        var response = await service.ProcessMessage(conversationId, payload.Text!);

        return Ok(new
        {
            conversationId,
            response.Text
        });
    }
}