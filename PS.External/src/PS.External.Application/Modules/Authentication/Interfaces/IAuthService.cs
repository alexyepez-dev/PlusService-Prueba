using System;
using PS.External.Domain.Modules.Authentication.Entities;

namespace PS.External.Application.Modules.Authentication.Interfaces;

public interface IAuthService
{
    AuthToken ObtainToken();
    bool VerifyToken(string token);
}
