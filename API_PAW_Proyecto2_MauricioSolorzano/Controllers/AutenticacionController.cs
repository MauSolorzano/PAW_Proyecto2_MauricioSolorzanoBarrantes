
using API_PAW_Proyecto2_MauricioSolorzano.DTOs;
using API_PAW_Proyecto2_MauricioSolorzano.Services;
using Microsoft.AspNetCore.Mvc;

namespace API_PAW_Proyecto2_MauricioSolorzano.Controllers
{
    //Controller para manejar la autenticación de usuarios, incluyendo el inicio de sesión y la generación de tokens JWT.
    [ApiController]
    [Route("api/[controller]")]
    public class AutenticacionController : ControllerBase
    {
        // Inyección de dependencias del servicio de autenticación
        private readonly ServicioAutenticacion _servicioAutenticacion;
        // Constructor del controlador que recibe el servicio de autenticación como parámetro
        public AutenticacionController(
            ServicioAutenticacion servicioAutenticacion)
        {
            _servicioAutenticacion = servicioAutenticacion;
        }
        // Endpoint para iniciar sesión y generar un token JWT
        [HttpPost("login")]
        public async Task<IActionResult> IniciarSesion(
            [FromBody] LoginDTO datos)
        {
            // Llamada al servicio de autenticación para iniciar sesión con los datos proporcionados
            var respuesta = await _servicioAutenticacion.IniciarSesionAsync(datos);
            // Si la respuesta es nula, significa que las credenciales son incorrectas,
            // por lo que se devuelve un estado 401 Unauthorized con un mensaje de error
            if (respuesta == null)
            {
                return Unauthorized(new
                {
                    mensaje = "Correo electrónico o contraseña incorrectos."
                });
            }
            // Si la autenticación es exitosa, se devuelve un estado 200 OK con la respuesta que contiene el token JWT
            return Ok(respuesta);
        }
    }
}
