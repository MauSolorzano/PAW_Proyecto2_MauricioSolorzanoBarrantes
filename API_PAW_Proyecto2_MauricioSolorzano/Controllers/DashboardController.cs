using API_PAW_Proyecto2_MauricioSolorzano.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace API_PAW_Proyecto2_MauricioSolorzano.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DashboardController : ControllerBase
    {
        private readonly ServicioDashboard _servicio;

        public DashboardController(ServicioDashboard servicio)
        {
            _servicio = servicio;
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerIndicadores()
        {
            // Administrador consulta todos los indicadores
            if (User.IsInRole("Administrador"))
            {
                // Obtener indicadores generales
                var indicadores = await _servicio.ObtenerIndicadoresGeneralesAsync();
                // Retornar los indicadores generales como respuesta
                return Ok(indicadores);
            }

            // Usuario consulta únicamente sus proyectos
            var idUsuario = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!.Value
            );
            // Obtener indicadores de los proyectos del usuario
            var indicadoresUsuario = await _servicio
                .ObtenerIndicadoresPorUsuarioAsync(idUsuario);

            return Ok(indicadoresUsuario);
        }
    }
}
