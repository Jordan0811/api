using Microsoft.AspNetCore.Mvc;
using PracticaAPI_03.Context;
using Microsoft.EntityFrameworkCore;

namespace PracticaAPI_03.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AutorizacionesController : Controller
    {
        private readonly ModelContext _context;

        public AutorizacionesController(ModelContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAutorizaciones()
        {
            var autorizaciones = await _context.Autorizaciones
                .Include(a => a.servicio)
                .ToListAsync();
            return Ok(autorizaciones);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAutorizacion(int id)
        {
            var autorizacion = await _context.Autorizaciones
                .Include(a => a.servicio)
                .FirstOrDefaultAsync(a => a.id == id);

            if (autorizacion == null)
            {
                return NotFound("Autorización no encontrada");
            }
            return Ok(autorizacion);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAutorizacion(Autorizacion autorizacion)
        {
            // Validar que el servicio exista
            var servicio = await _context.Servicios.FindAsync(autorizacion.servicioId);
            if (servicio == null)
            {
                return BadRequest("El servicio asociado no existe");
            }

            // Opcional: Validar si el servicio requiere autorización
            if (!servicio.requiereAutorizacion)
            {
                // Podríamos guardarlo de todos modos o retornar un aviso, guardarlo es seguro
            }

            autorizacion.servicio = null; // Evitar que EF intente re-insertar el servicio
            autorizacion.created_at = DateTime.Now;

            _context.Autorizaciones.Add(autorizacion);
            await _context.SaveChangesAsync();
            return Ok("Autorización creada exitosamente");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAutorizacion(int id, Autorizacion autorizacion)
        {
            if (id != autorizacion.id)
            {
                return BadRequest("El ID no coincide");
            }

            var existingAutorizacion = await _context.Autorizaciones.FindAsync(id);
            if (existingAutorizacion == null)
            {
                return NotFound("Autorización no encontrada");
            }

            // Validar que el servicio exista si se cambia
            var servicio = await _context.Servicios.FindAsync(autorizacion.servicioId);
            if (servicio == null)
            {
                return BadRequest("El servicio asociado no existe");
            }

            existingAutorizacion.numeroAutorizacion = autorizacion.numeroAutorizacion;
            existingAutorizacion.servicioId = autorizacion.servicioId;
            existingAutorizacion.pacienteNombre = autorizacion.pacienteNombre;
            existingAutorizacion.fechaEmision = autorizacion.fechaEmision;
            existingAutorizacion.estado = autorizacion.estado;
            existingAutorizacion.observaciones = autorizacion.observaciones;
            existingAutorizacion.updated_at = DateTime.Now;

            await _context.SaveChangesAsync();
            return Ok("Autorización actualizada exitosamente");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAutorizacion(int id)
        {
            var autorizacion = await _context.Autorizaciones.FindAsync(id);
            if (autorizacion == null)
            {
                return NotFound("Autorización no encontrada");
            }

            _context.Autorizaciones.Remove(autorizacion);
            await _context.SaveChangesAsync();
            return Ok("Autorización eliminada exitosamente");
        }
    }
}
