using Api3Taldea.Dtos;
using Api3Taldea.Repositorioak;
using Microsoft.AspNetCore.Mvc;

namespace Api3Taldea.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : BaseApiController
    {
        private readonly LangileaRepository _repo = new LangileaRepository();

        // POST api/auth/login
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDto dto)
        {
            var langilea = _repo.ErabiltzaileazLortu(dto.Erabiltzailea);

            if (langilea == null || !BCrypt.Net.BCrypt.Verify(dto.Pasahitza, langilea.PasswordHash))
                return Error(401, "UNAUTHORIZED", "Erabiltzailea edo pasahitza okerra");

            if (langilea.Blokeatuta)
                return Error(403, "FORBIDDEN", "Langilea blokeatuta dago");

            var erantzuna = new LangileaDto
            {
                Id = langilea.Id,
                Erabiltzailea = langilea.Erabiltzailea,
                Izena = langilea.Izena,
                Abizenak = langilea.Abizenak,
                Rola = langilea.Rola.Izena
            };

            return Success(erantzuna, 200, "Login zuzena");
        }
    }
}
