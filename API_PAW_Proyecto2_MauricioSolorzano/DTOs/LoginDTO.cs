namespace API_PAW_Proyecto2_MauricioSolorzano.DTOs
{
    //Clase DTO para el login de usuario
    //DTO: Data Transfer Object
    public class LoginDTO
    {
        public string Email { get; set; } = string.Empty;

        public string Contrasena { get; set; } = string.Empty;
    }
}