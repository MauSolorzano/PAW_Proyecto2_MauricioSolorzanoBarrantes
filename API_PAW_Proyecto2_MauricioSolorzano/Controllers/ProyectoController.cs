
using API_PAW_Proyecto2_MauricioSolorzano.DTOs.Proyectos;
using API_PAW_Proyecto2_MauricioSolorzano.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace API_PAW_Proyecto2_MauricioSolorzano.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProyectosController : ControllerBase
    {
        // Servicio para manejar la lógica de negocio relacionada con los proyectos
        private readonly ServicioProyectos _servicioProyectos;
        // Constructor que recibe el servicio de proyectos como parámetro
        public ProyectosController(ServicioProyectos servicioProyectos)
        {
            _servicioProyectos = servicioProyectos;
        }

        // Obtener proyectos
        [HttpGet]
        public async Task<IActionResult> ObtenerProyectos()
        {
            // Si es administrador, obtiene todos los proyectos
            if (User.IsInRole("Administrador"))
            {
                // Obtener todos los proyectos
                var proyectos = await _servicioProyectos.ObtenerProyectosAsync();
                return Ok(proyectos);
            }

            // Obtener el ID del usuario autenticado
            var idUsuarioTexto = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            // Validar que el ID del usuario sea un número válido
            if (!int.TryParse(idUsuarioTexto, out int idUsuario))
                return Unauthorized();

            // Obtener únicamente los proyectos asignados al usuario
            var proyectosUsuario = await _servicioProyectos
                .ObtenerProyectosPorUsuarioAsync(idUsuario);
            // Devolver los proyectos del usuario
            return Ok(proyectosUsuario);
        }

        // Obtener un proyecto por ID
        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerProyectoPorId(int id)
        {
            // Validar que el ID del proyecto sea un número válido
            if (id <= 0)
                // Devolver un error si el ID del proyecto no es válido
                return BadRequest(new { mensaje = "El ID del proyecto no es válido." });
            // Obtener el proyecto por su ID
            var proyecto = await _servicioProyectos.ObtenerProyectoPorIdAsync(id);
            // Si el proyecto no existe, devolver un error
            if (proyecto == null)
                return NotFound(new { mensaje = "El proyecto no existe." });

            // Los administradores pueden consultar cualquier proyecto
            if (User.IsInRole("Administrador"))
                // Devolver el proyecto si el usuario es administrador
                return Ok(proyecto);

            // Obtener el ID del usuario autenticado
            var idUsuarioTexto = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            // Validar que el ID del usuario sea un número válido
            if (!int.TryParse(idUsuarioTexto, out int idUsuario))
                return Unauthorized();

            // Verificar que el usuario tenga acceso al proyecto
            var tieneAcceso = await _servicioProyectos
                .UsuarioTieneAccesoAsync(id, idUsuario);
            // Si el usuario no tiene acceso, devolver un error
            if (!tieneAcceso)
                // Devolver un error indicando que el usuario no tiene acceso al proyecto
                return Forbid();
            // Devolver el proyecto si el usuario tiene acceso
            return Ok(proyecto);
        }

        // Crear un proyecto
        [HttpPost]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> CrearProyecto([FromBody] ProyectoCrearDTO datos)
        {
            // Validar que la fecha de finalización no sea anterior a la fecha de inicio
            if (datos.FechaFinEstimada.HasValue &&
                datos.FechaFinEstimada.Value < datos.FechaInicio)
            {
                // Devolver un error indicando que la fecha de finalización no puede ser anterior a la fecha de inicio
                return BadRequest(new
                {
                    mensaje = "La fecha de finalización no puede ser anterior a la fecha de inicio."
                });
            }
            // Validar que el responsable del proyecto exista y esté activo
            if (!await _servicioProyectos.ExisteResponsableAsync(datos.IdResponsable))
            {
                // Devolver un error indicando que el responsable seleccionado no existe o está inactivo
                return BadRequest(new
                {
                    mensaje = "El responsable seleccionado no existe o está inactivo."
                });
            }
            // Validar que todos los usuarios asignados existan y estén activos
            if (!await _servicioProyectos.UsuariosAsignadosExistenAsync(
                datos.IdsUsuariosAsignados))
            {
                return BadRequest(new
                {
                    mensaje = "Uno o varios usuarios seleccionados no existen o están inactivos."
                });
            }
            // Crear el proyecto utilizando el servicio de proyectos
            var proyecto = await _servicioProyectos.CrearProyectoAsync(datos);
            // Devolver el proyecto creado con un código de estado 201 (Created)
            return StatusCode(201, proyecto);
        }

        // Actualizar un proyecto
        [HttpPut("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> ActualizarProyecto(
            int id,
            [FromBody] ProyectoActualizarDTO datos)
        {
            // Validar que el ID del proyecto sea válido
            if (id <= 0)
                return BadRequest(new { mensaje = "El ID del proyecto no es válido." });

            // Validar que la fecha de finalización no sea anterior a la fecha de inicio
            if (datos.FechaFinEstimada.HasValue &&
                datos.FechaFinEstimada.Value < datos.FechaInicio)
            {
                return BadRequest(new
                {
                    mensaje = "La fecha de finalización no puede ser anterior a la fecha de inicio."
                });
            }
            // Validar que el responsable del proyecto exista y esté activo
            if (!await _servicioProyectos.ExisteResponsableAsync(datos.IdResponsable))
            {
                return BadRequest(new
                {
                    mensaje = "El responsable seleccionado no existe o está inactivo."
                });
            }

            // Validar que todos los usuarios asignados existan y estén activos
            if (!await _servicioProyectos.UsuariosAsignadosExistenAsync(
                datos.IdsUsuariosAsignados))
            {
                return BadRequest(new
                {
                    mensaje = "Uno o varios usuarios seleccionados no existen o están inactivos."
                });
            }

            // Actualizar el proyecto utilizando el servicio de proyectos
            var proyecto = await _servicioProyectos
                .ActualizarProyectoAsync(id, datos);
            // Si el proyecto no existe, devolver un error
            if (proyecto == null)
                return NotFound(new { mensaje = "El proyecto no existe." });
            //  Devolver el proyecto actualizado
            return Ok(proyecto);
        }

        // Cerrar un proyecto
        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> CerrarProyecto(int id)
        {
            // Validar que el ID del proyecto sea válido
            if (id <= 0)
                return BadRequest(new { mensaje = "El ID del proyecto no es válido." });
            // Cerrar el proyecto utilizando el servicio de proyectos
            var resultado = await _servicioProyectos.CerrarProyectoAsync(id);
            // Si el proyecto no existe, devolver un error
            if (!resultado)
                return NotFound(new { mensaje = "El proyecto no existe." });
            // Devolver un mensaje indicando que el proyecto fue cerrado correctamente
            return Ok(new
            {
                mensaje = "El proyecto fue cerrado correctamente."
            });
        }



        // Obtener los usuarios asignados a un proyecto
        [HttpGet("{id}/Usuarios")]
        public async Task<IActionResult> ObtenerUsuariosPorProyecto(int id)
        {
            // Validar que el ID del proyecto sea válido
            if (id <= 0)
                return BadRequest(new { mensaje = "El ID del proyecto no es válido." });
            // Obtener el proyecto por su ID
            var proyecto = await _servicioProyectos.ObtenerProyectoPorIdAsync(id);
            //  Si el proyecto no existe, devolver un error
            if (proyecto == null)
                return NotFound(new { mensaje = "El proyecto no existe." });
            // Obtener los usuarios asignados al proyecto utilizando el servicio de proyectos
            var usuarios = await _servicioProyectos.ObtenerUsuariosPorProyectoAsync(id);
            // Devolver la lista de usuarios asignados al proyecto
            return Ok(usuarios);
        }

    }
}
