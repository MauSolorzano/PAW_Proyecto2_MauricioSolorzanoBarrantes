namespace API_PAW_Proyecto2_MauricioSolorzano.Models
{
    public class Usuario
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string ContrasenaHash { get; set; } = string.Empty;

        public int IdRol { get; set; }

        public DateTime FechaRegistro { get; set; }

        public bool Activo { get; set; }

        public Rol? Rol { get; set; }

        public ICollection<Proyecto> ProyectosResponsable { get; set; } = new List<Proyecto>();

        public ICollection<Tarea> TareasAsignadas { get; set; } = new List<Tarea>();

        public ICollection<ProyectoUsuario> ProyectosUsuarios { get; set; } = new List<ProyectoUsuario>();
    }
}
