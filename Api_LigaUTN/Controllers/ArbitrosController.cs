using Api_LigaUTN.Data;
using Api_LigaUTN.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api_LigaUTN.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ArbitrosController : ControllerBase
    {
        private readonly LigaContext _context;

        public ArbitrosController(LigaContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult> Listar()
        {
            var arbitros = await _context.Arbitros.ToListAsync();
            return Ok(arbitros);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> Buscar(int id)
        {
            var arbitro = await _context.Arbitros.FindAsync(id);
            if (arbitro == null)
                return NotFound("no se encontro el arbitro");

            return Ok(arbitro);
        }

        [HttpPost]
        public async Task<ActionResult> Crear(Arbitro arbitro)
        {
            _context.Arbitros.Add(arbitro);
            await _context.SaveChangesAsync();
            return Ok(arbitro);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Editar(int id, Arbitro arbitro)
        {
            if (id != arbitro.Id)
                return BadRequest("el id no es el mismo");

            _context.Arbitros.Update(arbitro);
            await _context.SaveChangesAsync();
            return Ok(arbitro);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Eliminar(int id)
        {
            var arbitro = await _context.Arbitros.FindAsync(id);
            if (arbitro == null)
                return NotFound("no se encontro el arbitro");

           
            _context.Arbitros.Remove(arbitro);
            await _context.SaveChangesAsync();
            return Ok("arbitro eliminado");
        }
    }
}
