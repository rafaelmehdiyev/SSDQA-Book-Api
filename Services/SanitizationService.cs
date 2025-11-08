namespace BookApi.Services;

public static class SanitizationService
{
    public static string SanitizeString(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return string.Empty;

        var sanitized = input.Trim();

        sanitized = Regex.Replace(sanitized, "<.*?>", string.Empty);

        sanitized = Regex.Replace(sanitized, @"[<>""']", string.Empty);

        return sanitized;
    }
}
