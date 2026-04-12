using Microsoft.AspNetCore.Mvc;
using PS.External.Application.Modules.Authentication.Interfaces;
using PS.External.Presentation.Abstractions;

namespace PS.External.Presentation.Controllers.Authentication;

[Route("api/oauth")]
public class AuthController : ApiController
{
    [HttpPost("token")]
    public IActionResult Token([FromServices] IAuthService service)
        => Ok(service.ObtainToken());
}