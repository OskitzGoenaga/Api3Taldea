using Api3Taldea.Dtos;
using Api3Taldea.Modeloak;
using Microsoft.AspNetCore.Mvc;
using NHibernate.Linq;

namespace Api3Taldea.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : BaseApiController
    {
        // POST api/auth/login
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDto dto)
        {
            Langilea? langilea;

            // 1. Langile aktiboa izenaren arabera bilatu (rola ere kargatuta)
            using (var session = NHibernateHelper.OpenSession())
            {
                langilea = session.Query<Langilea>()
                    .Where(l => l.Izena == dto.Izena && l.Aktibo)
                    .Fetch(l => l.Rola)
                    .ToList()
                    .FirstOrDefault();
            }

            // 2. Pasahitza egiaztatu
            if (langilea == null || !BCrypt.Net.BCrypt.Verify(dto.Pasahitza, langilea.PasswordHash))
                return Error(401, "UNAUTHORIZED", "Izena edo pasahitza okerra");

            // 3. Blokeatuta dagoen begiratu
            if (langilea.Blokeatuta)
                return Error(403, "FORBIDDEN", "Langilea blokeatuta dago");

            var erantzuna = new LangileaDto
            {
                Id = langilea.Id,
                Izena = langilea.Izena,
                Abizenak = langilea.Abizenak,
                Rola = langilea.Rola.Izena
            };

            return Success(erantzuna, 200, "Login zuzena");
        }
    }
}
