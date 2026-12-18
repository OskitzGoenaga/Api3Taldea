using System.Text.RegularExpressions;
using Api3Taldea.Dtos;
using Api3Taldea.Modeloak;
using Api3Taldea.Repositorioak;
using Microsoft.AspNetCore.Mvc;
using NHibernate.Linq;

namespace Api3Taldea.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LangileakController : BaseApiController
    {
        private readonly LangileaRepository _repo = new LangileaRepository();

        // GET api/langileak
        [HttpGet]
        public IActionResult GetLangileak()
        {
            var langileak = _repo.GuztiakLortu();

            var erantzuna = langileak.Select(DtoBihurtu).ToList();

            return SuccessList(erantzuna, 200, "Langile guztiak kargatu dira.");
        }

        // GET api/langileak/5
        [HttpGet("{id:int}")]
        public IActionResult GetLangilea(int id)
        {
            using (var session = NHibernateHelper.OpenSession())
            {
                var langilea = session.Get<Langilea>(id);
                if (langilea == null || !langilea.Aktibo)
                    return NotFoundError($"Ez dago {id} id-a duen langilerik.");

                return Success(DtoBihurtu(langilea), 200, "Langilea kargatu da.");
            }
        }

        // POST api/langileak
        [HttpPost]
        public IActionResult CreateLangilea([FromBody] LangileaSortuDto dto)
        {
            // 1. Pasahitzaren araua egiaztatu
            var pasahitzErrorea = PasahitzaEgiaztatu(dto.Pasahitza);
            if (pasahitzErrorea != null)
                return Error(400, "VALIDATION_ERROR", "Pasahitza ez da egokia", pasahitzErrorea);

            using (var session = NHibernateHelper.OpenSession())
            using (var tx = session.BeginTransaction())
            {
                // 2. Rola existitzen den begiratu
                var rola = session.Get<Rola>(dto.RolId);
                if (rola == null)
                    return Error(400, "VALIDATION_ERROR", "Rola ez da existitzen", $"rolId: {dto.RolId}");

                // 3. Erabiltzailea ez dagoela hartuta begiratu
                var erabiltzailea = dto.Erabiltzailea.Trim();
                if (session.Query<Langilea>().Any(l => l.Erabiltzailea == erabiltzailea))
                    return Error(409, "CONFLICT", "Erabiltzaile hori badago", $"erabiltzailea: {erabiltzailea}");

                // 4. Objektua sortu (pasahitza BCrypt-ekin, inoiz ez testu arruntean)
                var langilea = new Langilea
                {
                    Erabiltzailea = erabiltzailea,
                    Izena = dto.Izena.Trim(),
                    Abizenak = dto.Abizenak.Trim(),
                    Rola = rola,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Pasahitza),
                    Blokeatuta = false,
                    Aktibo = true
                };

                // 5. Gorde eta commit (Id-a MySQL-k sortzen du)
                session.Save(langilea);
                tx.Commit();

                return Created(DtoBihurtu(langilea), 201, "Langilea sortu da.");
            }
        }

        // PUT api/langileak/5
        [HttpPut("{id:int}")]
        public IActionResult UpdateLangilea(int id, [FromBody] LangileaEguneratuDto dto)
        {
            // Pasahitza bidali bada bakarrik egiaztatu
            if (!string.IsNullOrWhiteSpace(dto.Pasahitza))
            {
                var pasahitzErrorea = PasahitzaEgiaztatu(dto.Pasahitza);
                if (pasahitzErrorea != null)
                    return Error(400, "VALIDATION_ERROR", "Pasahitza ez da egokia", pasahitzErrorea);
            }

            using (var session = NHibernateHelper.OpenSession())
            using (var tx = session.BeginTransaction())
            {
                var langilea = session.Get<Langilea>(id);
                if (langilea == null || !langilea.Aktibo)
                    return NotFoundError($"Ez dago {id} id-a duen langilerik.");

                var rola = session.Get<Rola>(dto.RolId);
                if (rola == null)
                    return Error(400, "VALIDATION_ERROR", "Rola ez da existitzen", $"rolId: {dto.RolId}");

                var erabiltzailea = dto.Erabiltzailea.Trim();
                if (session.Query<Langilea>().Any(l => l.Erabiltzailea == erabiltzailea && l.Id != id))
                    return Error(409, "CONFLICT", "Erabiltzaile hori badago", $"erabiltzailea: {erabiltzailea}");

                langilea.Erabiltzailea = erabiltzailea;
                langilea.Izena = dto.Izena.Trim();
                langilea.Abizenak = dto.Abizenak.Trim();
                langilea.Rola = rola;
                langilea.Blokeatuta = dto.Blokeatuta;   // false bidaliz desblokeatzen da

                if (!string.IsNullOrWhiteSpace(dto.Pasahitza))
                    langilea.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Pasahitza);

                session.Update(langilea);
                tx.Commit();

                return Success(DtoBihurtu(langilea), 200, "Langilea eguneratu da.");
            }
        }

        // DELETE api/langileak/5
        [HttpDelete("{id:int}")]
        public IActionResult DeleteLangilea(int id)
        {
            using (var session = NHibernateHelper.OpenSession())
            using (var tx = session.BeginTransaction())
            {
                var langilea = session.Get<Langilea>(id);
                if (langilea == null || !langilea.Aktibo)
                    return NotFoundError($"Ez dago {id} id-a duen langilerik.");

                langilea.Aktibo = false;
                session.Update(langilea);
                tx.Commit();

                return NoContent();
            }
        }

        private static LangileaDto DtoBihurtu(Langilea l) => new()
        {
            Id = l.Id,
            Erabiltzailea = l.Erabiltzailea,
            Izena = l.Izena,
            Abizenak = l.Abizenak,
            Rola = l.Rola.Izena
        };

        private static string? PasahitzaEgiaztatu(string pasahitza)
        {
            var faltak = new List<string>();
            if (pasahitza.Length < 8) faltak.Add("gutxienez 8 karaktere");
            if (!Regex.IsMatch(pasahitza, "[A-Z]")) faltak.Add("maiuskula bat");
            if (!Regex.IsMatch(pasahitza, "[a-z]")) faltak.Add("minuskula bat");
            if (!Regex.IsMatch(pasahitza, "[0-9]")) faltak.Add("zenbaki bat");
            if (!Regex.IsMatch(pasahitza, "[^a-zA-Z0-9]")) faltak.Add("ikur bat");

            return faltak.Count == 0 ? null : "Falta da: " + string.Join(", ", faltak);
        }
    }
}
