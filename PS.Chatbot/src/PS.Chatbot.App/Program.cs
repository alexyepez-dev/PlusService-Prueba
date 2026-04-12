using PS.Chatbot.Application.Extension;
using PS.Chatbot.Presentation.Extension;
using PS.Chatbot.Presentation.Middlewares;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;

services.AddControllers();
services.AddHttpClientConfiguration()
        .AddServices()
        .AddUseCases();

var app = builder.Build();

app.UseMiddleware<GlobalExceptionMiddleware>();
app.MapControllers();
app.Run();