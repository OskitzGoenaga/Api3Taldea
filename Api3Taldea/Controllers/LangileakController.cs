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
            var langileak = _repo.GuztiakLortu();

            var erantzuna = langileak.Select(l => new LangileaDto
            {
                Id = l.Id,
                Izena = l.Izena,
                Abizenak = l.Abizenak,
                Rola = l.Rola.Izena
            }).ToList();

            return SuccessList(erantzuna, 200, "Langile guztiak kargatu dira.");
        }
    }
}
