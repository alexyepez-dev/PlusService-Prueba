using PS.Chatbot.Application.Modules.Bot.Interfaces;
using PS.Chatbot.Application.Modules.Conversation.Interfaces;
using PS.Chatbot.Common.Constants;
using PS.Chatbot.Domain.Modules.Bot.Entities;
using PS.Chatbot.Domain.Modules.Conversation.Enums;

namespace PS.Chatbot.Application.Modules.Bot.Services;

public class BotService(
    IConversationService conversation,
    IBotUseCase useCase
) : IBotService
{
    public async Task<BotResponse> ProcessMessage(string conversationId, string text)
    {
        var message = text.Trim().ToLower();
        var state = conversation.GetStateOrCreateConversation(conversationId);

        if (message == Flow.CANCEL_COMMAND)
            return useCase.CancelFlow(conversationId);

        if (!state.FlowActive)
        {
            if (message.Contains(Flow.CREATE_TICKET_COMMAND))
                return useCase.StartFlow(conversationId);

            if (message.StartsWith(Flow.CHECK_TICKET_COMMAND))
            {
                var ticketId = text[Flow.CHECK_TICKET_COMMAND.Length..].Trim();
                return await useCase.CheckTicketStatus(conversationId, ticketId);
            }

            return new BotResponse(conversationId, Flow.UNKNOWN_MESSAGE);
        }

        return state.CurrentStep switch
        {
            FlowStep.RequestingName => useCase.RequestingNameFlow(conversationId, message),
            FlowStep.RequestingEmail => useCase.RequestingEmailFlow(conversationId, message),
            FlowStep.RequestingDescription => useCase.RequestingDescriptionFlow(conversationId, message),
            FlowStep.Confirmation => await useCase.RequestingConfirmationFlow(conversationId, message),
            _ => new BotResponse(conversationId, Flow.FLOW_ERROR)
        };
    }
}