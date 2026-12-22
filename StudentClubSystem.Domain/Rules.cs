using System.Globalization;

namespace StudentClubSystem.Domain;

public sealed class InvalidInput(string code, string message) : Exception(message)
{
    public string Code { get; } = code;
}

public sealed class Conflict(string code, string message) : Exception(message)
{
    public string Code { get; } = code;
}

public static class Rules
{
    public static string NameKey(string value) => value.ToUpper(CultureInfo.GetCultureInfo("az-Latn-AZ"));

    public static void PositiveId(long id)
    {
        if (id <= 0)
            throw new InvalidInput("invalid_id", "İdentifikator müsbət ədəd olmalıdır.");
    }

    public static string Text(string? value, string field, int maxLength, bool required = true)
    {
        var text = value?.Trim().Normalize() ?? "";
        if (required && text.All(c => char.IsWhiteSpace(c) || char.GetUnicodeCategory(c) == UnicodeCategory.Format))
            throw new InvalidInput("invalid_text", $"{field} boş ola bilməz.");

        if (text.Length > maxLength || text.Any(char.IsControl))
            throw new InvalidInput("invalid_text",
                $"{field} {(required ? 1 : 0)}–{maxLength} simvol olmalıdır. İdarəetmə simvollarına icazə verilmir.");

        return text;
    }
}
