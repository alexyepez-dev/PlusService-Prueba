using Microsoft.AspNetCore.Http;
using PS.Chatbot.Common.Constants;
using PS.Chatbot.Common.Exceptions;

namespace PS.Chatbot.Presentation.Middlewares;

public sealed class GlobalExceptionMiddleware(
    RequestDelegate request
)
{
    public async Task Invoke(HttpContext context)
    {
        try
        {
            await request(context);
        }
        catch (UnauthorizedException error)
        {
            context.Response.StatusCode = 401;
            context.Response.ContentType = "application/json";

            var response = new
            {
                StatusCode = 401,
                Message = Errors.YOU_ARE_NOT_AUTHORIZED,
                Detail = error.Message
            };

            await context.Response.WriteAsJsonAsync(response);
        }
        catch (NotFoundException error)
        {
            context.Response.StatusCode = 404;
            context.Response.ContentType = "application/json";

            var response = new
            {
                StatusCode = 404,
                Message = Errors.RESOURCE_NOT_AVAILABLE,
                Detail = error.Message
            };

            await context.Response.WriteAsJsonAsync(response);
        }
        catch (Exception error)
        {
            context.Response.StatusCode = 500;
            context.Response.ContentType = "application/json";

            var response = new
            {
                StatusCode = 500,
                Message = Errors.INTERNAL_SERVER_ERROR,
                Detail = error.Message
            };

            await context.Response.WriteAsJsonAsync(response);
        }
    }
}