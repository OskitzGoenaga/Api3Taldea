using System.Text.Json.Serialization;

namespace Api3Taldea.Dtos
{
    public class LangileaDto
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("erabiltzailea")]
        public string Erabiltzailea { get; set; } = string.Empty;

        [JsonPropertyName("izena")]
        public string Izena { get; set; } = string.Empty;

        [JsonPropertyName("abizenak")]
        public string Abizenak { get; set; } = string.Empty;

        [JsonPropertyName("rola")]
        public string Rola { get; set; } = string.Empty;
    }
}
