
using API_PAW_Proyecto2_MauricioSolorzano.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API_PAW_Proyecto2_MauricioSolorzano.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class EstadosController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public EstadosController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerEstados(string entidad)
        {
            // Validar que la entidad no sea nula o vacía
            if (string.IsNullOrWhiteSpace(entidad))
            {
                // Retornar un error si la entidad no es proporcionada
                return BadRequest(new
                {
                    mensaje = "Debe indicar la entidad: Proyecto o Tarea."
                });
            }
            // Validar que la entidad sea Proyecto o Tarea
            if (entidad != "Proyecto" && entidad != "Tarea")
            {
                // Retornar un error si la entidad no es válida
                return BadRequest(new
                {
                    mensaje = "La entidad debe ser Proyecto o Tarea."
                });
            }
            // Obtener los estados de la entidad especificada
            var estados = await _context.Estados
                .Where(e => e.EntidadAplicacion == entidad)
                .Select(e => new
                {
                    e.Id,
                    e.Nombre,
                    e.EntidadAplicacion
                })
                .ToListAsync();
            // Retornar la lista de estados
            return Ok(estados);
        }
    }
}
