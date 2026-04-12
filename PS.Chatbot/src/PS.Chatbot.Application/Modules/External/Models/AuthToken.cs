namespace PS.Chatbot.Application.Modules.External.Models;

public sealed record AuthToken(
    string AccessToken,
    DateTime ExpirationDate
);