namespace PS.External.Common.Exceptions;

public sealed class UnauthorizedException(string message) : Exception(message) { }