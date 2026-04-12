namespace PS.Chatbot.Common.Exceptions;

public sealed class NotFoundException(string message) : Exception(message) { }