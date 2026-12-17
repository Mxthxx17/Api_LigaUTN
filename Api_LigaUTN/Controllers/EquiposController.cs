using Api_LigaUTN.Data;
using Api_LigaUTN.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api_LigaUTN.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EquiposController : ControllerBase
    {
        private readonly LigaContext _context;

        public EquiposController(LigaContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult> Listar()
        {
            var equipos = await _context.Equipos.ToListAsync();
            return Ok(equipos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> Buscar(int id)
        {
            var equipo = await _context.Equipos.FindAsync(id);
            if (equipo == null)
                return NotFound("no se encontro el equipo");

            return Ok(equipo);
        }

        [HttpPost]
        public async Task<ActionResult> Crear(Equipo equipo)
        {
            var existe = await _context.Equipos.AnyAsync(x => x.Nombre == equipo.Nombre);
            if (existe)
                return BadRequest("ya hay un equipo con ese nombre");

            _context.Equipos.Add(equipo);
            await _context.SaveChangesAsync();
            return Ok(equipo);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Editar(int id, Equipo equipo)
        {
            if (id != equipo.Id)
                return BadRequest("el id no es el mismo");

            var existe = await _context.Equipos.AnyAsync(x => x.Nombre == equipo.Nombre && x.Id != id);
            if (existe)
                return BadRequest("ya hay un equipo con ese nombre");

            _context.Equipos.Update(equipo);
            await _context.SaveChangesAsync();
            return Ok(equipo);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Eliminar(int id)
        {
            var equipo = await _context.Equipos.FindAsync(id);
            if (equipo == null)
                return NotFound("no se encontro el equipo");

            var tieneJugadores = await _context.Jugadores.AnyAsync(x => x.EquipoId == id);
            var tienePartidos = await _context.Partidos.AnyAsync(x => x.EquipoLocalId == id || x.EquipoVisitanteId == id);
            if (tieneJugadores || tienePartidos)
                return BadRequest("no se puede eliminar porque tiene jugadores o partidos");

            _context.Equipos.Remove(equipo);
            await _context.SaveChangesAsync();
            return Ok("equipo eliminado");
        }
    }
}
