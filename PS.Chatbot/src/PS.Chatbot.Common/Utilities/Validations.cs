using System.Text.RegularExpressions;

namespace PS.Chatbot.Common.Utilities;

public static class Validations
{
    public static bool Email(string email)
        => Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
}