using System.Text.Json.Serialization;

namespace NarutoMVC.Models
{
    public class NarutoApiResponse<T>
    {
        [JsonPropertyName("characters")]
        public List<T>? Characters { get; set; }

        [JsonPropertyName("clans")]
        public List<T>? Clans { get; set; }

        [JsonPropertyName("villages")]
        public List<T>? Villages { get; set; }

        [JsonPropertyName("currentPage")]
        public int CurrentPage { get; set; }

        [JsonPropertyName("pageSize")]
        public int PageSize { get; set; }

        [JsonPropertyName("total")]
        public int Total { get; set; }

        public int TotalPages => PageSize > 0 ? (int)Math.Ceiling((double)Total / PageSize) : 1;

        // Helper genérico: devuelve la lista correcta según colección
        public List<T> Items => Characters ?? Clans ?? Villages ?? new List<T>();
    }

    // Modelo Clan
    public class NarutoClan
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("characters")]
        public List<NarutoCharacter> Characters { get; set; } = new();
    }
}