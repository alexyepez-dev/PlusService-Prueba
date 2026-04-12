using PS.External.Domain.Modules.Authentication.Entities;

namespace PS.External.Application.Modules.Authentication.Interfaces;

public interface IAuthUseCase
{
    AuthToken GenerateToken();
    bool TokenExpired(AuthToken token);
}