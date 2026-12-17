using Api_LigaUTN.Data;
using Api_LigaUTN.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api_LigaUTN.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InformesController : ControllerBase
    {
        private readonly LigaContext _context;

        public InformesController(LigaContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<ActionResult> Registrar(Informe informe)
        {
            informe.Partido = null;

            var hayPartido = await _context.Partidos.AnyAsync(x => x.Id == informe.PartidoId);
            if (!hayPartido)
                return BadRequest("el partido no existe");

            var yaTiene = await _context.Informes.AnyAsync(x => x.PartidoId == informe.PartidoId);
            if (yaTiene)
                return BadRequest("ese partido ya tiene informe");

            informe.FechaRegistro = DateTime.UtcNow;
            _context.Informes.Add(informe);
            await _context.SaveChangesAsync();
            return Ok(informe);
        }
    }
}
