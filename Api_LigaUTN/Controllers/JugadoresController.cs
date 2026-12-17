using Api_LigaUTN.Data;
using Api_LigaUTN.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api_LigaUTN.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JugadoresController : ControllerBase
    {
        private readonly LigaContext _context;

        public JugadoresController(LigaContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult> Listar()
        {
            var jugadores = await _context.Jugadores.Include(x => x.Equipo).ToListAsync();
            return Ok(jugadores);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> Buscar(int id)
        {
            var jugador = await _context.Jugadores.Include(x => x.Equipo).FirstOrDefaultAsync(x => x.Id == id);
            if (jugador == null)
                return NotFound("no se encontro el jugador");

            return Ok(jugador);
        }

        [HttpGet("cedula/{cedula}")]
        public async Task<ActionResult> BuscarPorCedula(string cedula)
        {
            var jugador = await _context.Jugadores.Include(x => x.Equipo).FirstOrDefaultAsync(x => x.Cedula == cedula);
            if (jugador == null)
                return NotFound("no hay jugador con esa cedula");

            return Ok(jugador);
        }

        [HttpPost]
        public async Task<ActionResult> Crear(Jugador jugador)
        {
            jugador.Equipo = null; 

            var hayEquipo = await _context.Equipos.AnyAsync(x => x.Id == jugador.EquipoId);
            if (!hayEquipo)
                return BadRequest("el equipo no existe");

            var cedulaRepetida = await _context.Jugadores.AnyAsync(x => x.Cedula == jugador.Cedula);
            if (cedulaRepetida)
                return BadRequest("esa cedula ya esta registrada");

            var camisetaRepetida = await _context.Jugadores.AnyAsync(x => x.EquipoId == jugador.EquipoId && x.NumeroCamiseta == jugador.NumeroCamiseta);
            if (camisetaRepetida)
                return BadRequest("ese numero de camiseta ya lo tiene otro jugador del equipo");

            _context.Jugadores.Add(jugador);
            await _context.SaveChangesAsync();
            return Ok(jugador);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Editar(int id, Jugador jugador)
        {
            if (id != jugador.Id)
                return BadRequest("el id no es el mismo");

            jugador.Equipo = null;

            var cedulaRepetida = await _context.Jugadores.AnyAsync(x => x.Cedula == jugador.Cedula && x.Id != id);
            if (cedulaRepetida)
                return BadRequest("esa cedula ya esta registrada");

            var camisetaRepetida = await _context.Jugadores.AnyAsync(x => x.EquipoId == jugador.EquipoId && x.NumeroCamiseta == jugador.NumeroCamiseta && x.Id != id);
            if (camisetaRepetida)
                return BadRequest("ese numero de camiseta ya lo tiene otro jugador del equipo");

            _context.Jugadores.Update(jugador);
            await _context.SaveChangesAsync();
            return Ok(jugador);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Eliminar(int id)
        {
            var jugador = await _context.Jugadores.FindAsync(id);
            if (jugador == null)
                return NotFound("no se encontro el jugador");

            var fueConvocado = await _context.Convocatorias.AnyAsync(x => x.JugadorId == id);
            if (fueConvocado)
                return BadRequest("no se puede eliminar porque ya fue convocado a un partido");

            _context.Jugadores.Remove(jugador);
            await _context.SaveChangesAsync();
            return Ok("jugador eliminado");
        }
    }
}
