
using System.ComponentModel.DataAnnotations;

namespace API_PAW_Proyecto2_MauricioSolorzano.DTOs.Proyectos
{
    public class ProyectoActualizarDTO
    {
        [Required]
        public string Nombre { get; set; } = string.Empty;

        public string? Descripcion { get; set; }

        [Required]
        public DateTime FechaInicio { get; set; }

        public DateTime? FechaFinEstimada { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int IdResponsable { get; set; }
        public List<int> IdsUsuariosAsignados { get; set; } = new();

    }
}
