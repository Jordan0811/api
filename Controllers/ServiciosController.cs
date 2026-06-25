using Microsoft.AspNetCore.Mvc;
using PracticaAPI_03.Context;
using Microsoft.EntityFrameworkCore;

namespace PracticaAPI_03.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ServiciosController : Controller
    {
        private readonly ModelContext _context;
        public ServiciosController(ModelContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetServicios()
        {
            var servicios = await _context.Servicios.ToListAsync();
            return Ok(servicios);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetServicio(int id)
        {
            var servicio = await _context.Servicios.FindAsync(id);
            if (servicio == null)
            {
                return NotFound("Servicio no encontrado");
            }
            return Ok(servicio);
        }

        [HttpPost]
        public async Task<IActionResult> CreateServicio(Servicio servicio)
        {
            _context.Servicios.Add(servicio);
            await _context.SaveChangesAsync();
            return Ok("Servicio creado exitosamente");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateServicio(int id, Servicio servicio)
        {
            if (id != servicio.id)
            {
                return BadRequest("El ID no coincide");
            }

            var existingServicio = await _context.Servicios.FindAsync(id);
            if (existingServicio == null)
            {
                return NotFound("Servicio no encontrado");
            }

            existingServicio.codigo = servicio.codigo;
            existingServicio.nombre = servicio.nombre;
            existingServicio.precio = servicio.precio;
            existingServicio.estado = servicio.estado;
            existingServicio.requiereAutorizacion = servicio.requiereAutorizacion;
            existingServicio.updated_at = DateTime.Now;

            await _context.SaveChangesAsync();
            return Ok("Servicio actualizado exitosamente");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteServicio(int id) 
        {
            var servicio = await _context.Servicios.FindAsync(id);
            if (servicio == null)
            {
                return NotFound("Servicio no encontrado");
            }

            _context.Servicios.Remove(servicio);
            await _context.SaveChangesAsync();
            return Ok("Servicio eliminado exitosamente");
        }
    }
}
