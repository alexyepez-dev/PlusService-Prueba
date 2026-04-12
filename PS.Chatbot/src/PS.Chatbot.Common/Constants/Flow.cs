namespace PS.Chatbot.Common.Constants;

public static class Flow
{
    // Constantes existentes
    public const string FLOW_WAS_CANCELED = "El flujo fue cancelado";
    public const string PERFECT_WHATS_YOUR_NAME = "Perfecto, ¿cuál es tu nombre?";
    public const string REQUEST_EMAIL = "Gracias, ahora dime tu email";
    public const string REQUEST_DESCRIPTION = "Perfecto, describe tu problema.";
    public const string FLOW_CANCELLED_TICKET = "Flujo cancelado. No se creó ningún ticket.";
    public static string STATUS_TICKET(string ticketId, string status)
        => $"El estado del ticket {ticketId} es: {status}";
    public static string SUMMARY_CONFIRMATION(string name, string email, string description)
        => $"Resumen:\nNombre: {name}\nEmail: {email}\nDescripción: {description}\n¿Confirmas que deseas crear el ticket? (sí/no)";
    public static string TICKET_CREATED(string ticketId)
        => $"Tu ticket ha sido creado con éxito. ID: {ticketId}";

    // Nuevas constantes para BotService
    public const string CANCEL_COMMAND = "cancelar";
    public const string CHECK_TICKET_COMMAND = "ver estado del ticket";
    public const string UNKNOWN_MESSAGE = "No entendí tu mensaje";
    public const string FLOW_ERROR = "Ocurrió un error en el flujo.";
    public const string CREATE_TICKET_COMMAND = "crear ticket";
}