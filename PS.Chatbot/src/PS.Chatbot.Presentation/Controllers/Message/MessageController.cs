using Microsoft.AspNetCore.Mvc;
using PS.Chatbot.Application.Modules.Bot.Interfaces;
using PS.Chatbot.Domain.Modules.Messages.Entities;

namespace PS.Chatbot.Presentation.Controllers.Message;

[Route("api/messages")]
public class MessageController : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> SendMessage(
        [FromBody] UserMessage payload,
        [FromServices] IBotService service
    )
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