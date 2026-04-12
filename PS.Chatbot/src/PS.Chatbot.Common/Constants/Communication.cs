namespace PS.Chatbot.Common.Constants;

public static class Communication
{
    public const string OBTAIN_TOKEN = "api/oauth/token";
    public static string OBTAIN_TICKET(string ticketId)
        => $"api/tickets?ticketId={ticketId}";
}