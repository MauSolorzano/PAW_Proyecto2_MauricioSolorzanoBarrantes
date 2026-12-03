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

        // Crear una tarea
        [HttpPost]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> CrearTarea([FromBody] TareaCrearDTO datos)
        {
            // Validar que el ID del proyecto sea un número válido
            if (!await _servicioTareas.ExisteProyectoActivoAsync(datos.IdProyecto))
            {
                // Devolver un error indicando que el proyecto no existe o está cerrado
                return BadRequest(new
                {
                    mensaje = "El proyecto no existe o está cerrado."
                });
            }
            // Validar que el ID del estado sea un número válido
            if (!await _servicioTareas.ExistePrioridadAsync(datos.IdPrioridad))
            {
                // Devolver un error indicando que la prioridad no existe
                return BadRequest(new
                {
                    mensaje = "La prioridad seleccionada no existe."
                });
            }
            // Validar que el ID del estado sea un número válido
            if (datos.IdAsignado.HasValue)
            {
                // Validar que el usuario asignado exista, esté activo y pertenezca al proyecto
                var usuarioValido = await _servicioTareas.UsuarioPuedeSerAsignadoAsync(
                    datos.IdAsignado.Value,
                    datos.IdProyecto
                );
                // Si el usuario asignado no es válido, devolver un error
                if (!usuarioValido)
                {
                    return BadRequest(new
                    {
                        mensaje = "El usuario asignado no existe, está inactivo o no pertenece al proyecto."
                    });
                }
            }
            // Validar que la fecha de vencimiento no sea anterior a la fecha actual
            if (datos.FechaVencimiento.HasValue &&
                datos.FechaVencimiento.Value.Date < DateTime.Now.Date)
            {
                //  Devolver un error indicando que la fecha de vencimiento no puede ser anterior a la fecha actual
                return BadRequest(new
                {
                    mensaje = "La fecha de vencimiento no puede ser anterior a la fecha actual."
                });
            }
            // Crear la tarea utilizando el servicio de tareas
            var tarea = await _servicioTareas.CrearTareaAsync(datos);
            // Devolver la tarea creada con un código de estado 201 (Created)
            return StatusCode(201, tarea);
        }

        // Actualizar una tarea
        [HttpPut("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> ActualizarTarea(
            int id,
            [FromBody] TareaActualizarDTO datos)
        {
            // Validar que el ID de la tarea sea un número válido
            if (id <= 0)
                return BadRequest(new { mensaje = "El ID de la tarea no es válido." });
            // Validar que el ID del estado sea un número válido
            if (!await _servicioTareas.ExisteEstadoTareaAsync(datos.IdEstado))
            {
                // Devolver un error indicando que el estado no existe o no corresponde a una tarea
                return BadRequest(new
                {
                    mensaje = "El estado seleccionado no existe o no corresponde a una tarea."
                });
            }
            // Validar que el ID de la prioridad sea un número válido
            if (!await _servicioTareas.ExistePrioridadAsync(datos.IdPrioridad))
            {
                // Devolver un error indicando que la prioridad no existe
                return BadRequest(new
                {
                    mensaje = "La prioridad seleccionada no existe."
                });
            }

            // Consultar la tarea para conocer su proyecto
            var tareaActual = await _servicioTareas.ObtenerTareaPorIdAsync(id);
            // Si la tarea no existe, devolver un error
            if (tareaActual == null)
                return NotFound(new { mensaje = "La tarea no existe." });
            // Validar que el usuario asignado exista, esté activo y pertenezca al proyecto
            if (datos.IdAsignado.HasValue)
            {
                // Validar que el usuario asignado exista, esté activo y pertenezca al proyecto
                var usuarioValido = await _servicioTareas.UsuarioPuedeSerAsignadoAsync(
                    datos.IdAsignado.Value,
                    tareaActual.IdProyecto
                );
                // Si el usuario asignado no es válido, devolver un error
                if (!usuarioValido)
                {
                    // Devolver un error indicando que el usuario asignado no existe, está inactivo o no pertenece al proyecto
                    return BadRequest(new
                    {
                        mensaje = "El usuario asignado no existe, está inactivo o no pertenece al proyecto."
                    });
                }
            }
            // Validar que la fecha de vencimiento no sea anterior a la fecha actual
            if (datos.FechaVencimiento.HasValue &&
                datos.FechaVencimiento.Value.Date < DateTime.Now.Date)
            {
                // Devolver un error indicando que la fecha de vencimiento no puede ser anterior a la fecha actual
                return BadRequest(new
                {
                    mensaje = "La fecha de vencimiento no puede ser anterior a la fecha actual."
                });
            }
            // Actualizar la tarea utilizando el servicio de tareas
            var tarea = await _servicioTareas.ActualizarTareaAsync(id, datos);
            // Si la tarea no existe, devolver un error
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
