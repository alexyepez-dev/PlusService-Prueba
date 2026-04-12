using PS.Chatbot.Domain.Modules.Conversation.Enums;

namespace PS.Chatbot.Domain.Modules.Conversation.Entities;

public sealed class ConversationState
{
    public bool FlowActive { get; set; }
    public FlowStep CurrentStep { get; set; }
    public Dictionary<string, string> Data { get; set; } = [];
}