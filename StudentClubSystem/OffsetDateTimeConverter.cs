using System.Text.Json;
using System.Text.Json.Serialization;

namespace StudentClubSystem.Api;

public sealed class OffsetDateTimeConverter : JsonConverter<DateTimeOffset>
{
    public override DateTimeOffset Read(ref Utf8JsonReader reader, Type type, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.String && reader.GetString() is { } text &&
            (text.EndsWith('Z') || (text.Length >= 6 && text[^6] is '+' or '-' && text[^3] == ':')) &&
            reader.TryGetDateTimeOffset(out var value))
            return value;

        throw new JsonException("Tarixi saat qurşağı ilə yazın. Məsələn, 2030-05-15T16:00:00+04:00.");
    }

    public override void Write(Utf8JsonWriter writer, DateTimeOffset value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value);
}
