using System.ComponentModel.DataAnnotations;

namespace API_PAW_Proyecto2_MauricioSolorzano.DTOs.Tarea
{
    public class TareaActualizarDTO
    {
        [Required]
        [StringLength(150)]
        public string Titulo { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Descripcion { get; set; }

        public int? IdAsignado { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int IdEstado { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int IdPrioridad { get; set; }

        public DateTime? FechaVencimiento { get; set; }
    }
}
