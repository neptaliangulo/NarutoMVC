using NarutoMVC.Models;
using System.Text.Json;

namespace NarutoMVC.Services
{
    public class NarutoService
    {
        private readonly HttpClient _http;
        private const string BaseUrl = "https://dattebayo-api.onrender.com";

        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public NarutoService(HttpClient http)
        {
            _http = http;
            // Timeout generoso: la API en Render free tier puede tardar en despertar
            _http.Timeout = TimeSpan.FromSeconds(30);
        }

        public async Task<NarutoApiResponse<NarutoCharacter>> GetCharactersAsync(int page = 1, int limit = 20)
        {
            var json = await _http.GetStringAsync($"{BaseUrl}/characters?page={page}&limit={limit}");
            return JsonSerializer.Deserialize<NarutoApiResponse<NarutoCharacter>>(json, _jsonOptions)
                   ?? new NarutoApiResponse<NarutoCharacter>();
        }

        public async Task<NarutoCharacter?> GetCharacterByIdAsync(int id)
        {
            var json = await _http.GetStringAsync($"{BaseUrl}/characters/{id}");
            return JsonSerializer.Deserialize<NarutoCharacter>(json, _jsonOptions);
        }

        public async Task<List<NarutoCharacter>> SearchCharactersByNameAsync(string name)
        {
            var json = await _http.GetStringAsync($"{BaseUrl}/characters?name={Uri.EscapeDataString(name)}&limit=20");
            var response = JsonSerializer.Deserialize<NarutoApiResponse<NarutoCharacter>>(json, _jsonOptions);
            return response?.Items ?? new List<NarutoCharacter>();
        }

        public async Task<NarutoApiResponse<NarutoClan>> GetClansAsync(int page = 1, int limit = 20)
        {
            var json = await _http.GetStringAsync($"{BaseUrl}/clans?page={page}&limit={limit}");
            return JsonSerializer.Deserialize<NarutoApiResponse<NarutoClan>>(json, _jsonOptions)
                   ?? new NarutoApiResponse<NarutoClan>();
        }
    }
}
