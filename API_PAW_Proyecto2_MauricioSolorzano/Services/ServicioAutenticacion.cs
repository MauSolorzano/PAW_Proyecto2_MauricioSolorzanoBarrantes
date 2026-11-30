using API_PAW_Proyecto2_MauricioSolorzano.Data;
using API_PAW_Proyecto2_MauricioSolorzano.DTOs;
using API_PAW_Proyecto2_MauricioSolorzano.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;


namespace API_PAW_Proyecto2_MauricioSolorzano.Services
{
    // Servicio para la autenticación de usuarios y generación de tokens JWT
    public class ServicioAutenticacion
    {

        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly PasswordHasher<Usuario> _passwordHasher;

        public ServicioAutenticacion(
            ApplicationDbContext context,
            IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
            _passwordHasher = new PasswordHasher<Usuario>();
        }

        public async Task<LoginRespuestaDTO?> IniciarSesionAsync(LoginDTO datos)
        {
            // Buscar el usuario por correo electrónico
            var usuario = await _context.Usuarios
                .Include(u => u.Rol)
                .FirstOrDefaultAsync(u => u.Email == datos.Email);

            // Verificar que el usuario exista y esté activo
            if (usuario == null || !usuario.Activo)
            {
                return null;
            }

            // Verificar la contraseña
            var resultado = _passwordHasher.VerifyHashedPassword(
                usuario,
                usuario.ContrasenaHash,
                datos.Contrasena
            );

            if (resultado == PasswordVerificationResult.Failed)
            {
                return null;
            }

            // Configuración del token
            var claveJwt = _configuration["Jwt:Key"]
                ?? throw new InvalidOperationException("No se encontro la clave JWT.");

            var emisor = _configuration["Jwt:Issuer"];
            var audiencia = _configuration["Jwt:Audience"];

            var minutos = int.Parse(
                _configuration["Jwt:ExpirationMinutes"] ?? "60"
            );

            var expiracion = DateTime.UtcNow.AddMinutes(minutos);

            // Información que contendrá el token
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(ClaimTypes.Name, usuario.Nombre),
                new Claim(ClaimTypes.Email, usuario.Email),
                new Claim(ClaimTypes.Role, usuario.Rol!.Nombre)
            };

            // Crear el token
            var llave = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(claveJwt)
            );

            var credenciales = new SigningCredentials(
                llave,
                SecurityAlgorithms.HmacSha256
            );

            var token = new JwtSecurityToken(
                issuer: emisor,
                audience: audiencia,
                claims: claims,
                expires: expiracion,
                signingCredentials: credenciales
            );

            return new LoginRespuestaDTO
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                IdUsuario = usuario.Id,
                Nombre = usuario.Nombre,
                Email = usuario.Email,
                Rol = usuario.Rol.Nombre,
                Expiracion = expiracion
            };
        }
    }
}
