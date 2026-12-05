
using API_PAW_Proyecto2_MauricioSolorzano.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API_PAW_Proyecto2_MauricioSolorzano.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PrioridadesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PrioridadesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerPrioridades()
        {
            var prioridades = await _context.Prioridades
                .Select(p => new
                {
                    p.Id,
                    p.Nombre
                })
                .ToListAsync();

            return Ok(prioridades);
        }
    }
}
