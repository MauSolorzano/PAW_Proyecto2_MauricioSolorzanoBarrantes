namespace API_PAW_Proyecto2_MauricioSolorzano.DTOs
{
    //Clase DTO para la respuesta del login de usuario
    //DTO: Data Transfer Object
    public class LoginRespuestaDTO
    {
        public string Token { get; set; } = string.Empty;

        public int IdUsuario { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Rol { get; set; } = string.Empty;

        public DateTime Expiracion { get; set; }
    }
}