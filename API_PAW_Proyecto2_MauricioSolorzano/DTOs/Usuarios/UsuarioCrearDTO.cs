using System.ComponentModel.DataAnnotations;

namespace API_PAW_Proyecto2_MauricioSolorzano.DTOs
{
    public class UsuarioCrearDTO
    {
        [Required]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(8)]
        public string Contrasena { get; set; } = string.Empty;

        [Required]
        [Range(1, int.MaxValue)]
        public int IdRol { get; set; }
    }
}