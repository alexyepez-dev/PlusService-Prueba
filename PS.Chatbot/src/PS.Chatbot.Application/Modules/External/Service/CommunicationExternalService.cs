using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using PS.Chatbot.Application.Modules.Bot.DTOs;
using PS.Chatbot.Application.Modules.External.Models;
using PS.Chatbot.Common.Constants;
using PS.Chatbot.Common.Exceptions;

namespace PS.Chatbot.Application.Modules.External.Service;

public sealed class CommunicationExternalService(
    HttpClient http
) //: ICommunicationExternalService
{
    private string? cachedToken;
    private DateTime tokenExpiration;

    public async Task<string> ObtainToken()
    {
        if (cachedToken != null && DateTime.UtcNow < tokenExpiration)
            return cachedToken;

        var response = await http.PostAsync(Communication.OBTAIN_TOKEN, null);
        response.EnsureSuccessStatusCode();

        var authToken = await response.Content.ReadFromJsonAsync<AuthToken>() ?? throw new Exception();
        cachedToken = authToken.AccessToken;
        tokenExpiration = authToken.ExpirationDate;

        return cachedToken;
    }

    public async Task<string> CreateTicket(CreateTicketDto dto)
    {
        var token = await ObtainToken();
        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await http.PostAsJsonAsync("api/tickets", dto);

        if (response.StatusCode == HttpStatusCode.Unauthorized)
            throw new UnauthorizedException(Errors.INVALID_OR_EXPIRED_TOKEN);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsStringAsync();

    }

    public async Task<Ticket> ObtainTicket(string ticketId)
    {
        var token = await ObtainToken();
        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await http.GetAsync(Communication.OBTAIN_TICKET(ticketId));

        if (response.StatusCode == HttpStatusCode.NotFound)
            throw new NotFoundException(Errors.RESOURCE_NOT_FOUND);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<Ticket>();
    }
}