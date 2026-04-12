namespace PS.Chatbot.Application.Modules.External.Interfaces;

public interface ICommunicationExternalService
{
    Task<string> ObtainToken();
}