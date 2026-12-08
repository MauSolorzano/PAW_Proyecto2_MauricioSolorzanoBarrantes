
using API_PAW_Proyecto2_MauricioSolorzano.Data;
using API_PAW_Proyecto2_MauricioSolorzano.DTOs;
using API_PAW_Proyecto2_MauricioSolorzano.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace API_PAW_Proyecto2_MauricioSolorzano.Services
{
    public class ServicioUsuarios
    {
        // Instancia de ApplicationDbContext para interactuar con la base de datos
        private readonly ApplicationDbContext _context;
        // Instancia de PasswordHasher para manejar el hash de contraseñas
        private readonly PasswordHasher<Usuario> _passwordHasher;
        // Constructor que recibe ApplicationDbContext como parámetro
        public ServicioUsuarios(ApplicationDbContext context)
        {
            _context = context;
            _passwordHasher = new PasswordHasher<Usuario>();
        }

        // Consultar todos los usuarios
        public async Task<List<UsuarioRespuestaDTO>> ObtenerUsuariosAsync()
        {
            // Consultar todos los usuarios y mapearlos a UsuarioRespuestaDTO
            var usuarios = await _context.Usuarios
                .Include(u => u.Rol)
                .Select(u => new UsuarioRespuestaDTO
                {
                    Id = u.Id,
                    Nombre = u.Nombre,
                    Email = u.Email,
                    IdRol = u.IdRol,
                    Rol = u.Rol!.Nombre,
                    FechaRegistro = u.FechaRegistro,
                    Activo = u.Activo
                })
                .ToListAsync();
            // Devolver la lista de usuarios
            return usuarios;
        }

        // Consultar un usuario por su ID
        public async Task<UsuarioRespuestaDTO?> ObtenerUsuarioPorIdAsync(int id)
        {
            // Consultar el usuario por su ID y mapearlo a UsuarioRespuestaDTO
            var usuario = await _context.Usuarios
                .Include(u => u.Rol)
                .FirstOrDefaultAsync(u => u.Id == id);
            // Si el usuario no existe, devolver null
            if (usuario == null)
            {
                return null;
            }
            // Devolver el usuario mapeado a UsuarioRespuestaDTO
            return new UsuarioRespuestaDTO
            {
                Id = usuario.Id,
                Nombre = usuario.Nombre,
                Email = usuario.Email,
                IdRol = usuario.IdRol,
                Rol = usuario.Rol!.Nombre,
                FechaRegistro = usuario.FechaRegistro,
                Activo = usuario.Activo
            };
        }

        // Comprobar si un correo ya está registrado
        public async Task<bool> ExisteCorreoAsync(
            string email,
            int? idExcluir = null)
        {
            // Consultar si existe un usuario con el correo especificado, excluyendo un ID si se proporciona
            return await _context.Usuarios.AnyAsync(u =>
                u.Email == email &&
                (!idExcluir.HasValue || u.Id != idExcluir.Value));
        }

        // Comprobar si un rol existe
        public async Task<bool> ExisteRolAsync(int idRol)
        {
            // Consultar si existe un rol con el ID especificado
            return await _context.Roles.AnyAsync(r => r.Id == idRol);
        }

        // Registrar un usuario
        public async Task<UsuarioRespuestaDTO> CrearUsuarioAsync(
            UsuarioCrearDTO datos)
        {
            // Consultar el rol del usuario
            var rol = await _context.Roles.FindAsync(datos.IdRol);
            // Crear un nuevo usuario con los datos proporcionados
            var usuario = new Usuario
            {
                Nombre = datos.Nombre,
                Email = datos.Email,
                IdRol = datos.IdRol,
                FechaRegistro = DateTime.Now,
                Activo = true
            };
            // Hashear la contraseña del usuario
            usuario.ContrasenaHash = _passwordHasher.HashPassword(
                usuario,
                datos.Contrasena
            );
            // Agregar el usuario a la base de datos
            _context.Usuarios.Add(usuario);
            // Guardar los cambios en la base de datos
            await _context.SaveChangesAsync();
            // Devolver el usuario creado mapeado a UsuarioRespuestaDTO
            return new UsuarioRespuestaDTO
            {
                Id = usuario.Id,
                Nombre = usuario.Nombre,
                Email = usuario.Email,
                IdRol = usuario.IdRol,
                Rol = rol!.Nombre,
                FechaRegistro = usuario.FechaRegistro,
                Activo = usuario.Activo
            };
        }

        // Actualizar un usuario
        public async Task<UsuarioRespuestaDTO?> ActualizarUsuarioAsync(
            int id,
            UsuarioActualizarDTO datos)
        {
            // Consultar el usuario por su ID
            var usuario = await _context.Usuarios
                .Include(u => u.Rol)
                .FirstOrDefaultAsync(u => u.Id == id);
            // Si el usuario no existe, devolver null
            if (usuario == null)
            {
                return null;
            }
            // Consultar el rol del usuario
            var rol = await _context.Roles.FindAsync(datos.IdRol);
            // Actualizar los datos del usuario
            usuario.Nombre = datos.Nombre;
            usuario.Email = datos.Email;
            usuario.IdRol = datos.IdRol;
            // Guardar los cambios en la base de datos
            await _context.SaveChangesAsync();
            // Devolver el usuario actualizado mapeado a UsuarioRespuestaDTO
            return new UsuarioRespuestaDTO
            {
                Id = usuario.Id,
                Nombre = usuario.Nombre,
                Email = usuario.Email,
                IdRol = usuario.IdRol,
                Rol = rol!.Nombre,
                FechaRegistro = usuario.FechaRegistro,
                Activo = usuario.Activo
            };
        }

        // Desactivar un usuario
        public async Task<bool> DesactivarUsuarioAsync(int id)
        {
            // Consultar el usuario por su ID
            var usuario = await _context.Usuarios.FindAsync(id);
            // Si el usuario no existe, devolver false
            if (usuario == null)
            {
                return false;
            }
            // Desactivar el usuario
            usuario.Activo = false;
            // Guardar los cambios en la base de datos
            await _context.SaveChangesAsync();
            // Devolver true indicando que el usuario fue desactivado
            return true;
        }
    }
}
