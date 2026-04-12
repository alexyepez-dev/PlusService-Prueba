namespace PS.Chatbot.Domain.Modules.Conversation.Enums;

public enum FlowStep
{
    None,
    RequestingName,
    RequestingEmail,
    RequestingDescription,
    Confirmation
}