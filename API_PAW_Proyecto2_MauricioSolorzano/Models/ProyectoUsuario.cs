namespace API_PAW_Proyecto2_MauricioSolorzano.Models
{
    public class ProyectoUsuario
    {
        public int Id { get; set; }

        public int IdProyecto { get; set; }

        public string Titulo { get; set; } = string.Empty;

        public string? Descripcion { get; set; }

        public int? IdAsignado { get; set; }

        public int IdEstado { get; set; }

        public int IdPrioridad { get; set; }

        public DateTime FechaCreacion { get; set; }

        public DateTime? FechaVencimiento { get; set; }

        public Proyecto? Proyecto { get; set; }

        public Usuario? Asignado { get; set; }

        public Estado? Estado { get; set; }

        public Prioridad? Prioridad { get; set; }
    }
}
