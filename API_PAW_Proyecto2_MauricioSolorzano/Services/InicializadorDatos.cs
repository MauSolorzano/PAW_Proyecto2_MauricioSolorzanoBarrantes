
using API_PAW_Proyecto2_MauricioSolorzano.Data;
using API_PAW_Proyecto2_MauricioSolorzano.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace API_PAW_Proyecto2_MauricioSolorzano.Services
{
    // Clase para inicializar los datos de la aplicación, como la creación del usuario administrador.
    public class InicializadorDatos
    {
        // Método para crear un usuario administrador si no existe.
        public static async Task CrearAdministradorAsync(
            ApplicationDbContext context,
            IConfiguration configuration)
        {
            // Buscar el rol Administrador
            var rolAdministrador = await context.Roles
                .FirstOrDefaultAsync(r => r.Nombre == "Administrador");
            // Si no existe el rol Administrador, lanzar una excepción
            if (rolAdministrador == null)
            {
                throw new InvalidOperationException(
                    "No existe el rol Administrador en la base de datos.");
            }

            // Comprobar si ya existe un administrador
            bool existeAdministrador = await context.Usuarios
                .AnyAsync(u => u.IdRol == rolAdministrador.Id);
            // Si ya existe un administrador, no hacer nada
            if (existeAdministrador)
            {
                return;
            }

            // Obtener las credenciales desde User Secrets
            // Se espera que las credenciales estén en el archivo de configuración bajo la sección "Administrador"
            var nombre = configuration["Administrador:Nombre"];
            var email = configuration["Administrador:Email"];
            var contrasena = configuration["Administrador:Contrasena"];
            // Validar que las credenciales no estén vacías
            if (string.IsNullOrWhiteSpace(nombre) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(contrasena))
            {
                // Lanzar una excepción si faltan las credenciales
                throw new InvalidOperationException(
                    "Faltan las credenciales iniciales del administrador.");
            }

            // Comprobar que el correo no esté registrado
            bool existeCorreo = await context.Usuarios
                .AnyAsync(u => u.Email == email);
            // Si el correo ya está registrado, lanzar una excepción
            if (existeCorreo)
            {
                throw new InvalidOperationException(
                    "El correo indicado ya pertenece a otro usuario.");
            }

            // Crear el administrador
            var administrador = new Usuario
            {
                Nombre = nombre,
                Email = email,
                IdRol = rolAdministrador.Id,
                FechaRegistro = DateTime.Now,
                Activo = true
            };

            // Generar el hash de la contraseña
            var passwordHasher = new PasswordHasher<Usuario>();
            // Asignar el hash de la contraseña al administrador
            administrador.ContrasenaHash = passwordHasher.HashPassword(
                administrador,
                contrasena
            );
            // Agregar el administrador a la base de datos
            context.Usuarios.Add(administrador);
            // Guardar los cambios en la base de datos
            await context.SaveChangesAsync();
        }
    }
}
