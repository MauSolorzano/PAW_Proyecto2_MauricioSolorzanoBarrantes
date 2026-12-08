
using System;

namespace PAW_Proyecto2_MauricioSolorzanoBarrantes.Models.Tareas
{
    public class TareaModelo
    {
        public int Id { get; set; }

        public int IdProyecto { get; set; }

        public string Proyecto { get; set; }

        public string Titulo { get; set; }

        public string Descripcion { get; set; }

        public int? IdAsignado { get; set; }

        public string Asignado { get; set; }
        public int IdEstado { get; set; }

        public string Estado { get; set; }

        public string Prioridad { get; set; }
        public int IdPrioridad { get; set; }


        public DateTime FechaCreacion { get; set; }

        public DateTime? FechaVencimiento { get; set; }
    }
}
