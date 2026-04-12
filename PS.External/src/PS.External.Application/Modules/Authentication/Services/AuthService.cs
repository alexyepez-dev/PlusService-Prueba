using PS.External.Application.Modules.Authentication.Interfaces;
using PS.External.Domain.Modules.Authentication.Entities;

namespace PS.External.Application.Modules.Authentication.Services;

internal sealed class AuthService(
    IAuthUseCase useCase
) : IAuthService
{
    private AuthToken? cachedToken;

    public AuthToken ObtainToken()
    {
        if (cachedToken == null || useCase.TokenExpired(cachedToken))
        {
            cachedToken = useCase.GenerateToken();
        }

        return cachedToken;
    }

    public bool VerifyToken(string token)
        => cachedToken != null &&
           cachedToken.AccessToken == token &&
           !useCase.TokenExpired(cachedToken);
}