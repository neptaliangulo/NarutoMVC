using System.Text.Json;
using System.Text.Json.Serialization;

namespace NarutoMVC.Models
{
    public class NarutoCharacter
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        [JsonConverter(typeof(StringOrArrayToStringConverter))]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("images")]
        [JsonConverter(typeof(StringOrArrayConverter))]
        public List<string> Images { get; set; } = new();

        [JsonPropertyName("debut")]
        public CharacterDebut? Debut { get; set; }

        [JsonPropertyName("family")]
        public JsonElement? Family { get; set; }

        [JsonPropertyName("jutsu")]
        [JsonConverter(typeof(StringOrArrayConverter))]
        public List<string> Jutsu { get; set; } = new();

        [JsonPropertyName("natureType")]
        [JsonConverter(typeof(StringOrArrayConverter))]
        public List<string> NatureType { get; set; } = new();

        [JsonPropertyName("personal")]
        public CharacterPersonal? Personal { get; set; }

        [JsonPropertyName("rank")]
        public CharacterRank? Rank { get; set; }

        [JsonPropertyName("tools")]
        [JsonConverter(typeof(StringOrArrayConverter))]
        public List<string> Tools { get; set; } = new();

        [JsonPropertyName("voiceActors")]
        public VoiceActors? VoiceActors { get; set; }

        // Helpers
        public string FirstImage => Images.Count > 0 ? Images[0] : string.Empty;
        public string Clan => Personal?.Clan ?? string.Empty;
        public string MainAffiliation => Personal?.Affiliation?.Count > 0 ? Personal.Affiliation[0] : string.Empty;
    }

    public class CharacterDebut
    {
        [JsonPropertyName("manga")]
        [JsonConverter(typeof(StringOrArrayToStringConverter))]
        public string? Manga { get; set; }

        [JsonPropertyName("anime")]
        [JsonConverter(typeof(StringOrArrayToStringConverter))]
        public string? Anime { get; set; }

        [JsonPropertyName("novel")]
        [JsonConverter(typeof(StringOrArrayToStringConverter))]
        public string? Novel { get; set; }

        [JsonPropertyName("movie")]
        [JsonConverter(typeof(StringOrArrayToStringConverter))]
        public string? Movie { get; set; }

        [JsonPropertyName("ova")]
        [JsonConverter(typeof(StringOrArrayToStringConverter))]
        public string? Ova { get; set; }

        [JsonPropertyName("appearsIn")]
        [JsonConverter(typeof(StringOrArrayToStringConverter))]
        public string? AppearsIn { get; set; }
    }

    public class CharacterPersonal
    {
        [JsonPropertyName("birthdate")]
        [JsonConverter(typeof(StringOrArrayToStringConverter))]
        public string? Birthdate { get; set; }

        [JsonPropertyName("sex")]
        [JsonConverter(typeof(StringOrArrayToStringConverter))]
        public string? Sex { get; set; }

        [JsonPropertyName("status")]
        [JsonConverter(typeof(StringOrArrayToStringConverter))]
        public string? Status { get; set; }

        [JsonPropertyName("height")]
        [JsonConverter(typeof(StringOrArrayToStringConverter))]
        public string? Height { get; set; }

        [JsonPropertyName("weight")]
        [JsonConverter(typeof(StringOrArrayToStringConverter))]
        public string? Weight { get; set; }

        [JsonPropertyName("bloodType")]
        [JsonConverter(typeof(StringOrArrayToStringConverter))]
        public string? BloodType { get; set; }

        [JsonPropertyName("clan")]
        [JsonConverter(typeof(StringOrArrayToStringConverter))]
        public string? Clan { get; set; }

        [JsonPropertyName("affiliation")]
        [JsonConverter(typeof(StringOrArrayConverter))]
        public List<string>? Affiliation { get; set; }

        [JsonPropertyName("kekkeiGenkai")]
        [JsonConverter(typeof(StringOrArrayConverter))]
        public List<string>? KekkeiGenkai { get; set; }

        [JsonPropertyName("classification")]
        [JsonConverter(typeof(StringOrArrayConverter))]
        public List<string>? Classification { get; set; }

        [JsonPropertyName("occupation")]
        [JsonConverter(typeof(StringOrArrayConverter))]
        public List<string>? Occupation { get; set; }

        [JsonPropertyName("team")]
        [JsonConverter(typeof(StringOrArrayConverter))]
        public List<string>? Team { get; set; }

        [JsonPropertyName("titles")]
        [JsonConverter(typeof(StringOrArrayConverter))]
        public List<string>? Titles { get; set; }

        [JsonPropertyName("partner")]
        [JsonConverter(typeof(StringOrArrayConverter))]
        public List<string>? Partner { get; set; }

        [JsonPropertyName("tailed_beast")]
        [JsonConverter(typeof(StringOrArrayToStringConverter))]
        public string? TailedBeast { get; set; }

        [JsonPropertyName("jinchuriki")]
        [JsonConverter(typeof(StringOrArrayConverter))]
        public List<string>? Jinchuriki { get; set; }

        [JsonPropertyName("unique_traits")]
        [JsonConverter(typeof(StringOrArrayConverter))]
        public List<string>? UniqueTraits { get; set; }
    }

    public class CharacterRank
    {
        [JsonPropertyName("ninjaRank")]
        public Dictionary<string, string>? NinjaRank { get; set; }

        [JsonPropertyName("ninjaRegistration")]
        [JsonConverter(typeof(StringOrArrayToStringConverter))]
        public string? NinjaRegistration { get; set; }
    }

    public class VoiceActors
    {
        [JsonPropertyName("japanese")]
        [JsonConverter(typeof(StringOrArrayConverter))]
        public List<string>? Japanese { get; set; }

        [JsonPropertyName("english")]
        [JsonConverter(typeof(StringOrArrayConverter))]
        public List<string>? English { get; set; }
    }
}
