using System.Collections.Concurrent;
using PS.Chatbot.Application.Modules.Conversation.DTOs;
using PS.Chatbot.Application.Modules.Conversation.Interfaces;
using PS.Chatbot.Domain.Modules.Conversation.Entities;
using PS.Chatbot.Domain.Modules.Conversation.Enums;

namespace PS.Chatbot.Application.Modules.Conversation.Service;

internal sealed class ConversationService : IConversationService
{
    private readonly ConcurrentDictionary<string, ConversationState> conversationStore = new();

    public ConversationState GetStateOrCreateConversation(string conversationId)
        => conversationStore.GetOrAdd(
            conversationId,
            _ => new ConversationState()
        );

    public void Clear(string conversationId)
        => conversationStore.TryRemove(conversationId, out _);

    public void UpdateStep(
        string conversationId,
        FlowStep step
    )
    {
        var state = GetStateOrCreateConversation(conversationId);
        state.CurrentStep = step;
        state.FlowActive = step != FlowStep.None;
    }

    public void UpdateConversation(
        string conversationId,
        DictionaryDto dto
    )
    {
        var state = GetStateOrCreateConversation(conversationId);
        state.Data[dto.Key] = dto.Value;
    }
}