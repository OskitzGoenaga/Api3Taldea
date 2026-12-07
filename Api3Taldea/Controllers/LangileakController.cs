using Api3Taldea.Dtos;
using Api3Taldea.Repositorioak;
using Microsoft.AspNetCore.Mvc;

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
            // 1. Repositoriotik entitateak lortu (Langilea, PasswordHash barne)
            var langileak = _repo.LortuGuztiak();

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
