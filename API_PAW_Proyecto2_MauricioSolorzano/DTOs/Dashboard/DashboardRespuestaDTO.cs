namespace API_PAW_Proyecto2_MauricioSolorzano.DTOs.Dashboard
{
    public class DashboardRespuestaDTO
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
