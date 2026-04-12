using NUlid;

namespace PS.External.Common.Utilities;

public static class Security
{
    public static TimeSpan CreateTokenLifetime()
        => TimeSpan.FromMinutes(10);

    public static DateTime CreateExpirationDate(TimeSpan time)
        => DateTime.UtcNow.Add(time);

    public static string CreateToken(string prefix)
        => $"{prefix}-{Ulid.NewUlid()}";

    public static DateTime CreateDate()
        => DateTime.UtcNow;

    public static bool VerifyAuthHeader(string authHeader)
        => string.IsNullOrEmpty(authHeader) ||
           !authHeader.StartsWith("Bearer ");

    public static string ExtractToken(string authHeader)
        => authHeader["Bearer ".Length..];
}