using API_PAW_Proyecto2_MauricioSolorzano.DTOs.Tarea;
using API_PAW_Proyecto2_MauricioSolorzano.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace API_PAW_Proyecto2_MauricioSolorzano.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TareaController : ControllerBase
    {
        // Servicio para manejar la lógica de negocio relacionada con las tareas
        private readonly ServicioTareas _servicioTareas;

        public TareaController(ServicioTareas servicioTareas)
        {
            _servicioTareas = servicioTareas;
        }

        // Obtener todas las tareas o las tareas de un usuario
        [HttpGet]
        public async Task<IActionResult> ObtenerTareas()
        {
            // Administrador obtiene todas las tareas
            if (User.IsInRole("Administrador"))
            {
                // Obtener todas las tareas
                var tareas = await _servicioTareas.ObtenerTareasAsync();
                return Ok(tareas);
            }

            // Obtener ID del usuario autenticado
            var idUsuarioTexto = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            // Validar que el ID del usuario sea un número válido
            if (!int.TryParse(idUsuarioTexto, out int idUsuario))
                return Unauthorized();
            // Obtener únicamente las tareas de los proyectos a los que el usuario tiene acceso
            var tareasUsuario = await _servicioTareas
                .ObtenerTareasPorUsuarioAsync(idUsuario);
            // Devolver las tareas del usuario
            return Ok(tareasUsuario);
        }

        // Obtener una tarea por ID
        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerTareaPorId(int id)
        {
            // Validar que el ID de la tarea sea un número válido
            if (id <= 0)
                return BadRequest(new { mensaje = "El ID de la tarea no es válido." });
            // Consultar la tarea por su ID
            var tarea = await _servicioTareas.ObtenerTareaPorIdAsync(id);
            // Si la tarea no existe, devolver un error
            if (tarea == null)
                return NotFound(new { mensaje = "La tarea no existe." });

            // Administrador puede consultar cualquier tarea
            if (User.IsInRole("Administrador"))
                // Devolver la tarea encontrada
                return Ok(tarea);

            // Obtener ID del usuario autenticado
            var idUsuarioTexto = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            // Validar que el ID del usuario sea un número válido
            if (!int.TryParse(idUsuarioTexto, out int idUsuario))
                return Unauthorized();

            // Verificar acceso al proyecto de la tarea
            var tieneAcceso = await _servicioTareas
                .UsuarioTieneAccesoProyectoAsync(tarea.IdProyecto, idUsuario);
            // Si el usuario no tiene acceso, devolver un error
            if (!tieneAcceso)
                return Forbid();
            // Devolver la tarea encontrada
            return Ok(tarea);
        }

        [HttpPost]
        public async Task<IActionResult> CrearTarea([FromBody] TareaCrearDTO datos)
        {
            // Validar que el proyecto exista y esté activo
            if (!await _servicioTareas.ExisteProyectoActivoAsync(datos.IdProyecto))
            {
                return BadRequest(new
                {
                    mensaje = "El proyecto no existe o está cerrado."
                });
            }

            // Si no es administrador, verificar que pertenezca al proyecto
            if (!User.IsInRole("Administrador"))
            {
                var idUsuarioTexto = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (!int.TryParse(idUsuarioTexto, out int idUsuario))
                    return Unauthorized();

                var tieneAcceso = await _servicioTareas
                    .UsuarioTieneAccesoProyectoAsync(datos.IdProyecto, idUsuario);

                if (!tieneAcceso)
                    return Forbid();
            }

            // Validar que la prioridad exista
            if (!await _servicioTareas.ExistePrioridadAsync(datos.IdPrioridad))
            {
                return BadRequest(new
                {
                    mensaje = "La prioridad seleccionada no existe."
                });
            }

            // Validar que el usuario asignado pertenezca al proyecto
            if (datos.IdAsignado.HasValue)
            {
                var usuarioValido = await _servicioTareas.UsuarioPuedeSerAsignadoAsync(
                    datos.IdAsignado.Value,
                    datos.IdProyecto
                );

                if (!usuarioValido)
                {
                    return BadRequest(new
                    {
                        mensaje = "El usuario asignado no existe, está inactivo o no pertenece al proyecto."
                    });
                }
            }

            // Validar fecha de vencimiento
            if (datos.FechaVencimiento.HasValue &&
                datos.FechaVencimiento.Value.Date < DateTime.Now.Date)
            {
                return BadRequest(new
                {
                    mensaje = "La fecha de vencimiento no puede ser anterior a la fecha actual."
                });
            }

            // Crear la tarea
            var tarea = await _servicioTareas.CrearTareaAsync(datos);

            return StatusCode(201, tarea);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarTarea(
    int id,
    [FromBody] TareaActualizarDTO datos)
        {
            // Validar ID
            if (id <= 0)
                return BadRequest(new { mensaje = "El ID de la tarea no es válido." });

            // Consultar la tarea
            var tareaActual = await _servicioTareas.ObtenerTareaPorIdAsync(id);

            if (tareaActual == null)
                return NotFound(new { mensaje = "La tarea no existe." });

            // Si no es administrador, verificar que pertenezca al proyecto
            if (!User.IsInRole("Administrador"))
            {
                var idUsuarioTexto = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (!int.TryParse(idUsuarioTexto, out int idUsuario))
                    return Unauthorized();

                var tieneAcceso = await _servicioTareas
                    .UsuarioTieneAccesoProyectoAsync(tareaActual.IdProyecto, idUsuario);

                if (!tieneAcceso)
                    return Forbid();
            }

            // Validar estado
            if (!await _servicioTareas.ExisteEstadoTareaAsync(datos.IdEstado))
            {
                return BadRequest(new
                {
                    mensaje = "El estado seleccionado no existe o no corresponde a una tarea."
                });
            }

            // Validar prioridad
            if (!await _servicioTareas.ExistePrioridadAsync(datos.IdPrioridad))
            {
                return BadRequest(new
                {
                    mensaje = "La prioridad seleccionada no existe."
                });
            }

            // Validar usuario asignado
            if (datos.IdAsignado.HasValue)
            {
                var usuarioValido = await _servicioTareas.UsuarioPuedeSerAsignadoAsync(
                    datos.IdAsignado.Value,
                    tareaActual.IdProyecto
                );

                if (!usuarioValido)
                {
                    return BadRequest(new
                    {
                        mensaje = "El usuario asignado no existe, está inactivo o no pertenece al proyecto."
                    });
                }
            }

            // Validar fecha de vencimiento
            if (datos.FechaVencimiento.HasValue &&
                datos.FechaVencimiento.Value.Date < DateTime.Now.Date)
            {
                return BadRequest(new
                {
                    mensaje = "La fecha de vencimiento no puede ser anterior a la fecha actual."
                });
            }

            // Actualizar tarea
            var tarea = await _servicioTareas.ActualizarTareaAsync(id, datos);

            return Ok(tarea);
        }

        // Cancelar una tarea
        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> CancelarTarea(int id)
        {
            // Validar que el ID de la tarea sea un número válido
            if (id <= 0)
                return BadRequest(new { mensaje = "El ID de la tarea no es válido." });
            // Cancelar la tarea utilizando el servicio de tareas
            var resultado = await _servicioTareas.CancelarTareaAsync(id);
            // Si la tarea no existe, devolver un error
            if (!resultado)
                return NotFound(new { mensaje = "La tarea no existe." });
            // Devolver un mensaje indicando que la tarea fue cancelada correctamente
            return Ok(new
            {
                mensaje = "La tarea fue cancelada correctamente."
            });
        }
    }
}
