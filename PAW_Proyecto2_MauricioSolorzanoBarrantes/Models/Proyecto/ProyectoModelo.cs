
using System;

namespace PAW_Proyecto2_MauricioSolorzanoBarrantes.Models.Proyectos
{
    public class ProyectoModelo
    {
        public int Id { get; set; }

        public string Nombre { get; set; }

        public string Descripcion { get; set; }

        public DateTime FechaInicio { get; set; }

        public DateTime? FechaFinEstimada { get; set; }

        public string Estado { get; set; }

        public int IdResponsable { get; set; }

        public string Responsable { get; set; }

        public DateTime FechaCreacion { get; set; }
    }
}
