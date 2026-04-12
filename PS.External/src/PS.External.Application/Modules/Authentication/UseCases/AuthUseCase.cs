using PS.External.Application.Modules.Authentication.Interfaces;
using PS.External.Common.Constants;
using PS.External.Common.Utilities;
using PS.External.Domain.Modules.Authentication.Entities;
using PS.External.Domain.Modules.Authentication.Enums;

namespace PS.External.Application.Modules.Authentication.UseCases;

internal sealed class AuthUseCase : IAuthUseCase
{
    private readonly TimeSpan tokenLifetime = Security.CreateTokenLifetime();

    public AuthToken GenerateToken()
        => new(
        AccessToken: Security.CreateToken(Prefixes.ACCESS_TOKEN),
        ExpirationDate: Security.CreateExpirationDate(tokenLifetime),
        Type: TokenType.Bearer
    );

    public bool TokenExpired(AuthToken token)
        => DateTime.UtcNow >= token.ExpirationDate;
}