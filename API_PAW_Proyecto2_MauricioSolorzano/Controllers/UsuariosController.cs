
using API_PAW_Proyecto2_MauricioSolorzano.DTOs;
using API_PAW_Proyecto2_MauricioSolorzano.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_PAW_Proyecto2_MauricioSolorzano.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Administrador")]
    public class UsuariosController : ControllerBase
    {
        // Servicio para manejar la lógica de negocio relacionada con los usuarios
        private readonly ServicioUsuarios _servicioUsuarios;
        // Constructor que recibe ServicioUsuarios como parámetro
        public UsuariosController(ServicioUsuarios servicioUsuarios)
        {
            _servicioUsuarios = servicioUsuarios;
        }

        // GET: api/Usuarios
        [HttpGet]
        public async Task<IActionResult> ObtenerUsuarios()
        {
            // Consultar todos los usuarios
            var usuarios = await _servicioUsuarios.ObtenerUsuariosAsync();
            // Devolver la lista de usuarios
            return Ok(usuarios);
        }

        // GET: api/Usuarios/#
        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerUsuarioPorId(int id)
        {
            // Validar que el ID del usuario sea válido
            if (id <= 0)
            {
                // Devolver un error si el ID no es válido
                return BadRequest(new
                {
                    mensaje = "El ID del usuario no es válido."
                });
            }
            // Consultar el usuario por su ID
            var usuario = await _servicioUsuarios.ObtenerUsuarioPorIdAsync(id);
            // Si el usuario no existe, devolver un error
            if (usuario == null)
            {
                //  Devolver un error si el usuario no existe
                return NotFound(new
                {
                    mensaje = "El usuario no existe."
                });
            }
            // Devolver el usuario encontrado
            return Ok(usuario);
        }

        // POST: api/Usuarios
        [HttpPost]
        public async Task<IActionResult> CrearUsuario(
            [FromBody] UsuarioCrearDTO datos)
        {
            //Validar que el correo electrónico no esté registrado
            if (await _servicioUsuarios.ExisteCorreoAsync(datos.Email))
            {
                // Devolver un error si el correo electrónico ya está registrado
                return Conflict(new
                {
                    mensaje = "El correo electrónico ya está registrado."
                });
            }
            // Validar que el rol seleccionado exista
            if (!await _servicioUsuarios.ExisteRolAsync(datos.IdRol))
            {
                // Devolver un error si el rol seleccionado no existe
                return BadRequest(new
                {
                    mensaje = "El rol seleccionado no existe."
                });
            }
            // Crear el usuario y devolver la respuesta con el usuario creado
            var usuario = await _servicioUsuarios.CrearUsuarioAsync(datos);
            // Devolver la respuesta con el usuario creado
            return CreatedAtAction(
                nameof(ObtenerUsuarioPorId),
                new { id = usuario.Id },
                usuario
            );
        }

        // PUT: api/Usuarios/#
        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarUsuario(
            int id,
            [FromBody] UsuarioActualizarDTO datos)
        {
            // Validar que el ID del usuario sea válido
            if (id <= 0)
            {
                return BadRequest(new
                {
                    mensaje = "El ID del usuario no es válido."
                });
            }
            // Validar que el correo electrónico no esté registrado por otro usuario
            if (await _servicioUsuarios.ExisteCorreoAsync(datos.Email, id))
            {
                // Devolver un error si el correo electrónico ya está registrado por otro usuario
                return Conflict(new
                {
                    mensaje = "El correo electrónico ya está registrado por otro usuario."
                });
            }
            // Validar que el rol seleccionado exista
            if (!await _servicioUsuarios.ExisteRolAsync(datos.IdRol))
            {
                // Devolver un error si el rol seleccionado no existe
                return BadRequest(new
                {
                    mensaje = "El rol seleccionado no existe."
                });
            }
            // Actualizar el usuario y devolver la respuesta con el usuario actualizado
            var usuario = await _servicioUsuarios.ActualizarUsuarioAsync(id, datos);
            // Si el usuario no existe, devolver un error
            if (usuario == null)
            {
                // Devolver un error si el usuario no existe
                return NotFound(new
                {
                    mensaje = "El usuario no existe."
                });
            }
            // Devolver la respuesta con el usuario actualizado
            return Ok(usuario);
        }

        // DELETE: api/Usuarios/#
        [HttpDelete("{id}")]
        public async Task<IActionResult> DesactivarUsuario(int id)
        {
            // Validar que el ID del usuario sea válido
            if (id <= 0)
            {
                // Devolver un error si el ID no es válido
                return BadRequest(new
                {
                    mensaje = "El ID del usuario no es válido."
                });
            }
            // Desactivar el usuario y devolver la respuesta correspondiente
            var resultado = await _servicioUsuarios.DesactivarUsuarioAsync(id);
            // Si el usuario no existe, devolver un error
            if (!resultado)
            {
                return NotFound(new
                {
                    mensaje = "El usuario no existe."
                });
            }
            // Devolver un mensaje indicando que el usuario fue desactivado correctamente
            return Ok(new
            {
                mensaje = "El usuario fue desactivado correctamente."
            });
        }
    }
}
