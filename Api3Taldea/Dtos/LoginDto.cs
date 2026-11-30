using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Api3Taldea.Dtos
{
    public class LoginDto
    {
        [JsonPropertyName("izena")]
        [Required, StringLength(100)]
        public string Izena { get; set; } = string.Empty;

        [JsonPropertyName("pasahitza")]
        [Required, StringLength(100)]
        public string Pasahitza { get; set; } = string.Empty;
    }
}
