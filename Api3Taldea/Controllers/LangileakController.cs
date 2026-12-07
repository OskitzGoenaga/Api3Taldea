using Api3Taldea.Dtos;
using Api3Taldea.Modeloak;
using Microsoft.AspNetCore.Mvc;
using NHibernate.Linq;

namespace Api3Taldea.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LangileakController : BaseApiController
    {
        // GET api/langileak
        [HttpGet]
        public IActionResult GetLangileak()
        {
            List<Langilea> langileak;

            // 1. Datu basetik langile aktiboak lortu, izenaren arabera ordenatuta
            using (var session = NHibernateHelper.OpenSession())
            {
                langileak = session.Query<Langilea>()
                    .Where(l => l.Aktibo)          // ezabatutakoak (aktibo = false) ez
                    .OrderBy(l => l.Izena)
                    .Fetch(l => l.Rola)            // rola JOIN batekin kargatu (Fetch beti amaieran)
                    .ToList();                     // sesioa itxi aurretik exekutatu
            }

            // 2. Entitateak DTO bihurtu: PasswordHash ez da APItik ateratzen
            var erantzuna = langileak.Select(l => new LangileaDto
            {
                Id = l.Id,
                Izena = l.Izena,
                Abizenak = l.Abizenak,
                Rola = l.Rola.Izena
            }).ToList();

            // 3. Zerrenda bueltatu
            return SuccessList(erantzuna, 200, "Langile guztiak kargatu dira.");
        }
    }
}
