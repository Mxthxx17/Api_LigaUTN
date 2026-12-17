using Api_LigaUTN.Data;
using Api_LigaUTN.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api_LigaUTN.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GolesController : ControllerBase
    {
        private readonly LigaContext _context;

        public GolesController(LigaContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<ActionResult> Registrar(Gol gol)
        {
            gol.Jugador = null;
            gol.Partido = null;

            if (gol.Minuto < 1 || gol.Minuto > 120)
                return BadRequest("el minuto debe ser de 1 a 120");

            var hayPartido = await _context.Partidos.AnyAsync(x => x.Id == gol.PartidoId);
            if (!hayPartido)
                return BadRequest("el partido no existe");

            var convocado = await _context.Convocatorias.AnyAsync(x => x.PartidoId == gol.PartidoId && x.JugadorId == gol.JugadorId);
            if (!convocado)
                return BadRequest("El jugador no está convocado a este partido, no puede marcar");

            _context.Goles.Add(gol);
            await _context.SaveChangesAsync();
            return Ok(gol);
        }

        [HttpGet("goleadores")]
        public async Task<ActionResult> TablaGoleadores()
        {
            var tabla = await _context.Goles
                .GroupBy(x => new { x.JugadorId, x.Jugador!.Nombres, Equipo = x.Jugador.Equipo!.Nombre })
                .Select(g => new
                {
                    jugadorId = g.Key.JugadorId,
                    jugador = g.Key.Nombres,
                    equipo = g.Key.Equipo,
                    goles = g.Count()
                })
                .OrderByDescending(x => x.goles)
                .ToListAsync();

            return Ok(tabla);
        }
    }
}
