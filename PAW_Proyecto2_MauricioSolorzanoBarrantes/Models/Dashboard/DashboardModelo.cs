using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PAW_Proyecto2_MauricioSolorzanoBarrantes.Models.Dashboard
{
    public class DashboardModelo
    {
        // Indicadores de proyectos
        public int TotalProyectos { get; set; }

        public int ProyectosActivos { get; set; }

        public int ProyectosCerrados { get; set; }

        // Indicadores de tareas
        public int TotalTareas { get; set; }

        public int TareasPendientes { get; set; }

        public int TareasEnProgreso { get; set; }

        public int TareasCompletadas { get; set; }

        public int TareasCanceladas { get; set; }

        public int TareasVencidas { get; set; }
    }
}