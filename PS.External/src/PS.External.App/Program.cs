using PS.External.Application.Extension;
using PS.External.Presentation.Middlewares;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;

services.AddControllers()
        .ConfigureApiBehaviorOptions(
                opt => opt.SuppressModelStateInvalidFilter = true
                );
services.AddServices()
        .AddUseCases();

var app = builder.Build();

app.UseMiddleware<GlobalExceptionMiddleware>();
app.MapControllers();
app.Run();