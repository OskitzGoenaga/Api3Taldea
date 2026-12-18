using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Api3Taldea.Dtos
{
    // PUT api/langileak/{id}: langilea eguneratzeko datuak
    public class LangileaEguneratuDto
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

        [JsonPropertyName("rolId")]
        [Range(1, int.MaxValue)]
        public int RolId { get; set; }

        [JsonPropertyName("blokeatuta")]
        public bool Blokeatuta { get; set; }

        // Aukerakoa: null edo hutsik bada, pasahitza ez da aldatzen
        [JsonPropertyName("pasahitza")]
        [StringLength(100)]
        public string? Pasahitza { get; set; }
    }
}
