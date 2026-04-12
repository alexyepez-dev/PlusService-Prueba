using PS.Chatbot.Application.Modules.Conversation.DTOs;
using PS.Chatbot.Domain.Modules.Conversation.Entities;
using PS.Chatbot.Domain.Modules.Conversation.Enums;

namespace PS.Chatbot.Application.Modules.Conversation.Interfaces;

public interface IConversationService
{
    ConversationState GetStateOrCreateConversation(string conversationId);
    void Clear(string conversationId);
    void UpdateStep(
        string conversationId,
        FlowStep step
    );
    void UpdateConversation(
        string conversationId,
        DictionaryDto dto
    );
}