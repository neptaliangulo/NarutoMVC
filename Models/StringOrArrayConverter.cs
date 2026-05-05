using System.Text.Json;
using System.Text.Json.Serialization;

namespace NarutoMVC.Models
{
    public class StringOrArrayConverter : JsonConverter<List<string>>
    {
        public override List<string> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.String)
                return new List<string> { reader.GetString() ?? string.Empty };

            if (reader.TokenType == JsonTokenType.StartArray)
            {
                var list = new List<string>();
                while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
                {
                    if (reader.TokenType == JsonTokenType.String)
                        list.Add(reader.GetString() ?? string.Empty);
                    else if (reader.TokenType == JsonTokenType.Number)
                        list.Add(reader.TryGetInt64(out long n) ? n.ToString() : reader.GetDouble().ToString());
                    else if (reader.TokenType == JsonTokenType.StartObject || reader.TokenType == JsonTokenType.StartArray)
                    {
                        // Saltar objetos/arrays anidados sin leerlos
                        int depth = 1;
                        while (depth > 0 && reader.Read())
                        {
                            if (reader.TokenType == JsonTokenType.StartObject || reader.TokenType == JsonTokenType.StartArray) depth++;
                            else if (reader.TokenType == JsonTokenType.EndObject || reader.TokenType == JsonTokenType.EndArray) depth--;
                        }
                    }
                    // Null y otros tokens los ignoramos
                }
                return list;
            }

            reader.Skip();
            return new List<string>();
        }

        public override void Write(Utf8JsonWriter writer, List<string> value, JsonSerializerOptions options)
        {
            writer.WriteStartArray();
            foreach (var s in value) writer.WriteStringValue(s);
            writer.WriteEndArray();
        }
    }
}
