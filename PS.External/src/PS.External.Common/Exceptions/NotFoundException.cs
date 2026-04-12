namespace PS.External.Common.Exceptions;

public sealed class NotFoundException(string message) : Exception(message) { }