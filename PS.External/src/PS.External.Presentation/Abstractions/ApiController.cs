using Microsoft.AspNetCore.Mvc;
using PS.External.Common.Constants;
using PS.External.Common.Exceptions;
using PS.External.Common.Utilities;

namespace PS.External.Presentation.Abstractions;

[Route("api/[controller]")]
[ApiController]
public class ApiController : ControllerBase
{
    protected static void VerifyAuthHeader(string authHeader)
    {
        if (Security.VerifyAuthHeader(authHeader))
            throw new UnauthorizedException(Errors.TOKEN_NOT_PROVIDED);
    }

    protected static string ExtractToken(string authHeader)
        => Security.ExtractToken(authHeader);
}