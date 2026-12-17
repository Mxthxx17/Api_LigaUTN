using Api_LigaUTN.Data;
using Api_LigaUTN.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api_LigaUTN.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConvocatoriasController : ControllerBase
    {
        private readonly LigaContext _context;

        public ConvocatoriasController(LigaContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<ActionResult> Convocar(Convocatoria convocatoria)
        {
            convocatoria.Jugador = null;
            convocatoria.Partido = null;

            var partido = await _context.Partidos.FindAsync(convocatoria.PartidoId);
            if (partido == null)
                return BadRequest("el partido no existe");

            var jugador = await _context.Jugadores.FindAsync(convocatoria.JugadorId);
            if (jugador == null)
                return BadRequest("el jugador no existe");

            // local o del visitante
            if (jugador.EquipoId != partido.EquipoLocalId && jugador.EquipoId != partido.EquipoVisitanteId)
                return BadRequest("el jugador no es de ninguno de los equipos que juegan");

            var yaEsta = await _context.Convocatorias.AnyAsync(x => x.PartidoId == convocatoria.PartidoId && x.JugadorId == convocatoria.JugadorId);
            if (yaEsta)
                return BadRequest("ese jugador ya esta convocado");

            _context.Convocatorias.Add(convocatoria);
            await _context.SaveChangesAsync();
            return Ok(convocatoria);
        }
    }
}
