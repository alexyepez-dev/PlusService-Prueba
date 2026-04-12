using PS.Chatbot.Application.Modules.Bot.DTOs;
using PS.Chatbot.Application.Modules.Bot.Interfaces;
using PS.Chatbot.Application.Modules.Conversation.DTOs;
using PS.Chatbot.Application.Modules.Conversation.Interfaces;
using PS.Chatbot.Application.Modules.External.Service;
using PS.Chatbot.Common.Constants;
using PS.Chatbot.Common.Utilities;
using PS.Chatbot.Domain.Modules.Bot.Entities;
using PS.Chatbot.Domain.Modules.Conversation.Enums;

namespace PS.Chatbot.Application.Modules.Bot.UseCases;

internal sealed class BotUseCase(
    IConversationService conversation,
    CommunicationExternalService external
) : IBotUseCase
{
    public BotResponse CancelFlow(string conversationId)
    {
        conversation.Clear(conversationId);
        return new BotResponse(conversationId, Flow.FLOW_WAS_CANCELED);
    }

    public BotResponse StartFlow(string conversationId)
    {
        conversation.UpdateStep(conversationId, FlowStep.RequestingName);
        return new BotResponse(conversationId, Flow.PERFECT_WHATS_YOUR_NAME);
    }

    public async Task<BotResponse> CheckTicketStatus(string conversationId, string ticketId)
    {
        var ticket = await external.ObtainTicket(ticketId);
        return new BotResponse(
            conversationId,
            Flow.STATUS_TICKET(ticketId, ticket.Status)
        );
    }

    public BotResponse RequestingNameFlow(string conversationId, string message)
    {
        conversation.UpdateConversation(
            conversationId,
            new DictionaryDto(
                Key: "Name",
                Value: message
            )
        );

        conversation.UpdateStep(conversationId, FlowStep.RequestingEmail);

        return new BotResponse(conversationId, Flow.REQUEST_EMAIL);
    }

    public BotResponse RequestingEmailFlow(string conversationId, string message)
    {
        if (!Validations.Email(message))
            return new BotResponse(conversationId, Errors.INVALID_EMAIL);

        conversation.UpdateConversation(
            conversationId,
            new DictionaryDto(
                Key: "Email",
                Value: message
            )
        );

        conversation.UpdateStep(conversationId, FlowStep.RequestingDescription);

        return new BotResponse(conversationId, Flow.REQUEST_DESCRIPTION);
    }

    public BotResponse RequestingDescriptionFlow(string conversationId, string message)
    {
        conversation.UpdateConversation(
            conversationId,
            new DictionaryDto(
                Key: "Description",
                Value: message
            )
        );

        conversation.UpdateStep(conversationId, FlowStep.Confirmation);

        var data = conversation.GetStateOrCreateConversation(conversationId).Data;
        var summary = Flow.SUMMARY_CONFIRMATION(data["Name"], data["Email"], data["Description"]);

        return new BotResponse(conversationId, summary);
    }

    public async Task<BotResponse> RequestingConfirmationFlow(string conversationId, string message)
    {
        if (message == "si" || message == "sí")
            return await CreateTicket(conversationId);

        conversation.Clear(conversationId);

        return new BotResponse(conversationId, Flow.FLOW_CANCELLED_TICKET);
    }

    private async Task<BotResponse> CreateTicket(string conversationId)
    {
        var data = conversation.GetStateOrCreateConversation(conversationId).Data;
        var model = new CreateTicketDto(
            Name: data["Name"],
            Email: data["Email"],
            Description: data["Description"]
        );

        var ticketId = await external.CreateTicket(model);
        conversation.Clear(conversationId);

        return new BotResponse(conversationId, Flow.TICKET_CREATED(ticketId));
    }
}