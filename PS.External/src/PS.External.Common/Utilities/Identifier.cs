using NUlid;

namespace PS.External.Common.Utilities;

public static class Identifier
{
    public static string Generate(string prefix)
        => $"{prefix}-{Ulid.NewUlid()}";
}