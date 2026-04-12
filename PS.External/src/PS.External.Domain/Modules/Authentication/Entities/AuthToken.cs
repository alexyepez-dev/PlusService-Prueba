using PS.External.Domain.Modules.Authentication.Enums;

namespace PS.External.Domain.Modules.Authentication.Entities;

public sealed record AuthToken(
    string AccessToken,
    DateTime ExpirationDate,
    TokenType Type
);