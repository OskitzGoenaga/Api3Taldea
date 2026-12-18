using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Api3Taldea.Dtos
{
    // POST api/langileak: langile berria sortzeko datuak
    public class LangileaSortuDto
    {
        [JsonPropertyName("erabiltzailea")]
        [Required, StringLength(50, MinimumLength = 1)]
        public string Erabiltzailea { get; set; } = string.Empty;

        [JsonPropertyName("izena")]
        [Required, StringLength(100, MinimumLength = 1)]
        public string Izena { get; set; } = string.Empty;

        [JsonPropertyName("abizenak")]
        [Required, StringLength(150, MinimumLength = 1)]
        public string Abizenak { get; set; } = string.Empty;

        [JsonPropertyName("pasahitza")]
        [Required, StringLength(100)]
        public string Pasahitza { get; set; } = string.Empty;

        [JsonPropertyName("rolId")]
        [Range(1, int.MaxValue)]
        public int RolId { get; set; }
    }
}
