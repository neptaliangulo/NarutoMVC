using System.Text.Json;
using System.Text.Json.Serialization;

namespace NarutoMVC.Models
{
    /// <summary>
    /// Converter que acepta string, array de strings, o null → devuelve siempre string?.
    /// Si viene array, une los elementos con ", ".
    /// </summary>
    public class StringOrArrayToStringConverter : JsonConverter<string?>
    {
        public override string? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            switch (reader.TokenType)
            {
                case JsonTokenType.String:
                    return reader.GetString();

                case JsonTokenType.StartArray:
                    var parts = new List<string>();
                    while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
                    {
                        if (reader.TokenType == JsonTokenType.String)
                            parts.Add(reader.GetString() ?? string.Empty);
                        else if (reader.TokenType == JsonTokenType.StartObject)
                        {
                            using var doc = JsonDocument.ParseValue(ref reader);
                            parts.Add(doc.RootElement.ToString());
                        }
                        else
                            reader.Skip();
                    }
                    return parts.Count > 0 ? string.Join(", ", parts) : null;

                case JsonTokenType.Null:
                case JsonTokenType.None:
                    return null;

                default:
                    reader.Skip();
                    return null;
            }
        }

        public override void Write(Utf8JsonWriter writer, string? value, JsonSerializerOptions options)
        {
            if (value is null) writer.WriteNullValue();
            else writer.WriteStringValue(value);
        }
    }
}
