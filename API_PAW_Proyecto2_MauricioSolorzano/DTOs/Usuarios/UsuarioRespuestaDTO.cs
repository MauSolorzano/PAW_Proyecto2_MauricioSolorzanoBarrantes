namespace API_PAW_Proyecto2_MauricioSolorzano.DTOs
{
    public class UsuarioRespuestaDTO
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public int IdRol { get; set; }
        public string Rol { get; set; } = string.Empty;

        public DateTime FechaRegistro { get; set; }

        public bool Activo { get; set; }
    }
}