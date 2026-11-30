
namespace API_PAW_Proyecto2_MauricioSolorzano.DTOs.Proyectos
{
    public class ProyectoRespuestaDTO
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string? Descripcion { get; set; }

        public DateTime FechaInicio { get; set; }

        public DateTime? FechaFinEstimada { get; set; }

        public string Estado { get; set; } = string.Empty;

        public int IdResponsable { get; set; }

        public string Responsable { get; set; } = string.Empty;

        public DateTime FechaCreacion { get; set; }
    }
}
