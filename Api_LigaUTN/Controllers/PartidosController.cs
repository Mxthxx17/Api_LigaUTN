using Api_LigaUTN.Data;
using Api_LigaUTN.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api_LigaUTN.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PartidosController : ControllerBase
    {
        private readonly LigaContext _context;

        public PartidosController(LigaContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult> Listar()
        {
            var partidos = await _context.Partidos
                .Include(x => x.EquipoLocal)
                .Include(x => x.EquipoVisitante)
                .Include(x => x.Arbitro)
                .ToListAsync();

            return Ok(partidos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> Buscar(int id)
        {
            var partido = await _context.Partidos
                .Include(x => x.EquipoLocal)
                .Include(x => x.EquipoVisitante)
                .Include(x => x.Arbitro)
                .Include(x => x.Convocados).ThenInclude(c => c.Jugador)
                .Include(x => x.Goles).ThenInclude(g => g.Jugador)
                .Include(x => x.Informe)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (partido == null)
                return NotFound("no se encontro el partido");

            return Ok(partido);
        }

        [HttpPost]
        public async Task<ActionResult> Crear(Partido partido)
        {
            
            partido.EquipoLocal = null;
            partido.EquipoVisitante = null;
            partido.Arbitro = null;
            partido.Informe = null;
            partido.Convocados = new List<Convocatoria>();
            partido.Goles = new List<Gol>();

            if (partido.EquipoLocalId == partido.EquipoVisitanteId)
                return BadRequest("El equipo local y el visitante tienen que ser distintos");

            var hayLocal = await _context.Equipos.AnyAsync(x => x.Id == partido.EquipoLocalId);
            var hayVisitante = await _context.Equipos.AnyAsync(x => x.Id == partido.EquipoVisitanteId);
            if (!hayLocal || !hayVisitante)
                return BadRequest("uno de los equipos no existe");

            if (partido.ArbitroId != null)
            {
                var hayArbitro = await _context.Arbitros.AnyAsync(x => x.Id == partido.ArbitroId);
                if (!hayArbitro)
                    return BadRequest("el arbitro no existe");
            }

            
            var yaJuega = await _context.Partidos.AnyAsync(x => x.Fecha == partido.Fecha &&
                (x.EquipoLocalId == partido.EquipoLocalId || x.EquipoVisitanteId == partido.EquipoLocalId ||
                 x.EquipoLocalId == partido.EquipoVisitanteId || x.EquipoVisitanteId == partido.EquipoVisitanteId));
            if (yaJuega)
                return BadRequest("Uno de los equipos ya tiene un partido ese día");

            _context.Partidos.Add(partido);
            await _context.SaveChangesAsync();
            return Ok(partido);
        }

        [HttpPut("{id}/arbitro/{arbitroId}")]
        public async Task<ActionResult> AsignarArbitro(int id, int arbitroId)
        {
            var partido = await _context.Partidos.FindAsync(id);
            if (partido == null)
                return NotFound("no se encontro el partido");

            var hayArbitro = await _context.Arbitros.AnyAsync(x => x.Id == arbitroId);
            if (!hayArbitro)
                return BadRequest("el arbitro no existe");

            partido.ArbitroId = arbitroId;
            await _context.SaveChangesAsync();
            return Ok("arbitro asignado");
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Eliminar(int id)
        {
            var partido = await _context.Partidos.FindAsync(id);
            if (partido == null)
                return NotFound("no se encontro el partido");

            _context.Partidos.Remove(partido);
            await _context.SaveChangesAsync();
            return Ok("partido eliminado");
        }
    }
}
