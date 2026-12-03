using API_PAW_Proyecto2_MauricioSolorzano.Data;
using API_PAW_Proyecto2_MauricioSolorzano.DTOs.Dashboard;
using Microsoft.EntityFrameworkCore;

namespace API_PAW_Proyecto2_MauricioSolorzano.Services
{
    public class ServicioDashboard
    {
        private readonly ApplicationDbContext _context;

        public ServicioDashboard(ApplicationDbContext context)
        {
            _context = context;
        }

        // Indicadores generales para el administrador
        public async Task<DashboardRespuestaDTO> ObtenerIndicadoresGeneralesAsync()
        {
            // Crear un objeto DashboardRespuestaDTO para almacenar los indicadores
            var indicadores = new DashboardRespuestaDTO();
            // Obtener los indicadores de proyectos y tareas desde la base de datos
            indicadores.TotalProyectos = await _context.Proyectos.CountAsync();
            // Obtener el número de proyectos activos y cerrados    
            indicadores.ProyectosActivos = await _context.Proyectos
                .CountAsync(p => p.Estado!.Nombre == "Activo");
            // Obtener el número de proyectos cerrados
            indicadores.ProyectosCerrados = await _context.Proyectos
                .CountAsync(p => p.Estado!.Nombre == "Cerrado");
            // Obtener el número total de tareas
            indicadores.TotalTareas = await _context.Tareas.CountAsync();
            // Obtener el número de tareas pendientes
            indicadores.TareasPendientes = await _context.Tareas
                .CountAsync(t => t.Estado!.Nombre == "Pendiente");
            // Obtener el número de tareas en progreso
            indicadores.TareasEnProgreso = await _context.Tareas
                .CountAsync(t => t.Estado!.Nombre == "En progreso");
            // Obtener el número de tareas completadas
            indicadores.TareasCompletadas = await _context.Tareas
                .CountAsync(t => t.Estado!.Nombre == "Completada");
            // Obtener el número de tareas canceladas
            indicadores.TareasCanceladas = await _context.Tareas
                .CountAsync(t => t.Estado!.Nombre == "Cancelada");
            // Obtener el número de tareas vencidas
            indicadores.TareasVencidas = await _context.Tareas
                .CountAsync(t =>
                    t.FechaVencimiento < DateTime.Today &&
                    t.Estado!.Nombre != "Completada" &&
                    t.Estado.Nombre != "Cancelada");
            // Devolver los indicadores obtenidos
            return indicadores;
        }

        // Indicadores de los proyectos de un usuario
        public async Task<DashboardRespuestaDTO> ObtenerIndicadoresPorUsuarioAsync(int idUsuario)
        {
            // Crear un objeto DashboardRespuestaDTO para almacenar los indicadores
            var indicadores = new DashboardRespuestaDTO();
            // Obtener los proyectos y tareas del usuario desde la base de datos
            var proyectosUsuario = _context.Proyectos
                .Where(p => p.ProyectosUsuarios.Any(pu => pu.IdUsuario == idUsuario));
            // Obtener las tareas del usuario a través de los proyectos asociados
            var tareasUsuario = _context.Tareas
                .Where(t => t.Proyecto!.ProyectosUsuarios
                    .Any(pu => pu.IdUsuario == idUsuario));
            // Obtener los indicadores de proyectos y tareas del usuario
            indicadores.TotalProyectos = await proyectosUsuario.CountAsync();
            // Obtener el número de proyectos activos del usuario
            indicadores.ProyectosActivos = await proyectosUsuario
                .CountAsync(p => p.Estado!.Nombre == "Activo");
            //  Obtener el número de proyectos cerrados del usuario
            indicadores.ProyectosCerrados = await proyectosUsuario
                .CountAsync(p => p.Estado!.Nombre == "Cerrado");
            // Obtener el número total de tareas del usuario
            indicadores.TotalTareas = await tareasUsuario.CountAsync();
            // Obtener el número de tareas pendientes del usuario
            indicadores.TareasPendientes = await tareasUsuario
                .CountAsync(t => t.Estado!.Nombre == "Pendiente");
            // Obtener el número de tareas en progreso del usuario
            indicadores.TareasEnProgreso = await tareasUsuario
                .CountAsync(t => t.Estado!.Nombre == "En progreso");
            // Obtener el número de tareas completadas del usuario
            indicadores.TareasCompletadas = await tareasUsuario
                .CountAsync(t => t.Estado!.Nombre == "Completada");
            // Obtener el número de tareas canceladas del usuario
            indicadores.TareasCanceladas = await tareasUsuario
                .CountAsync(t => t.Estado!.Nombre == "Cancelada");
            // Obtener el número de tareas vencidas del usuario
            indicadores.TareasVencidas = await tareasUsuario
                .CountAsync(t =>
                    t.FechaVencimiento < DateTime.Today &&
                    t.Estado!.Nombre != "Completada" &&
                    t.Estado.Nombre != "Cancelada");
            // Devolver los indicadores obtenidos
            return indicadores;
        }
    }
}
