using API_PAW_Proyecto2_MauricioSolorzano.DTOs.Tarea;
using API_PAW_Proyecto2_MauricioSolorzano.Data;
using API_PAW_Proyecto2_MauricioSolorzano.Models;
using Microsoft.EntityFrameworkCore;

namespace API_PAW_Proyecto2_MauricioSolorzano.Services
{
    public class ServicioTareas
    {
        // Instancia del contexto de base de datos para acceder a las entidades
        private readonly ApplicationDbContext _context;
        // Constructor que inicializa el contexto de base de datos
        public ServicioTareas(ApplicationDbContext context)
        {
            _context = context;
        }

        // Obtener todas las tareas
        public async Task<List<TareaRespuestaDTO>> ObtenerTareasAsync()
        {
            // Obtener todas las tareas con sus detalles
            var tareas = await _context.Tareas
                .Select(t => new TareaRespuestaDTO
                {
                    Id = t.Id,
                    IdProyecto = t.IdProyecto,
                    Proyecto = t.Proyecto!.Nombre,
                    Titulo = t.Titulo,
                    Descripcion = t.Descripcion,
                    IdAsignado = t.IdAsignado,
                    Asignado = t.Asignado != null ? t.Asignado.Nombre : null,
                    IdEstado = t.IdEstado,
                    Estado = t.Estado!.Nombre,

                    IdPrioridad = t.IdPrioridad,
                    Prioridad = t.Prioridad!.Nombre,
                    FechaCreacion = t.FechaCreacion,
                    FechaVencimiento = t.FechaVencimiento
                })
                .ToListAsync();
            // Retornar la lista de tareas
            return tareas;
        }

        // Obtener tareas de los proyectos de un usuario
        public async Task<List<TareaRespuestaDTO>> ObtenerTareasPorUsuarioAsync(int idUsuario)
        {
            // Obtener todas las tareas de los proyectos a los que el usuario tiene acceso
            var tareas = await _context.Tareas
                .Where(t => t.Proyecto!.ProyectosUsuarios
                    .Any(pu => pu.IdUsuario == idUsuario))
                .Select(t => new TareaRespuestaDTO
                {
                    Id = t.Id,
                    IdProyecto = t.IdProyecto,
                    Proyecto = t.Proyecto!.Nombre,
                    Titulo = t.Titulo,
                    Descripcion = t.Descripcion,
                    IdAsignado = t.IdAsignado,
                    Asignado = t.Asignado != null ? t.Asignado.Nombre : null,
                    IdEstado = t.IdEstado,
                    Estado = t.Estado!.Nombre,

                    IdPrioridad = t.IdPrioridad,
                    Prioridad = t.Prioridad!.Nombre,
                    FechaCreacion = t.FechaCreacion,
                    FechaVencimiento = t.FechaVencimiento
                })
                .ToListAsync();
            // Retornar la lista de tareas del usuario
            return tareas;
        }

        // Obtener una tarea por ID
        public async Task<TareaRespuestaDTO?> ObtenerTareaPorIdAsync(int id)
        {
            // Obtener la tarea por su ID con sus detalles
            var tarea = await _context.Tareas
                .Where(t => t.Id == id)
                .Select(t => new TareaRespuestaDTO
                {
                    Id = t.Id,
                    IdProyecto = t.IdProyecto,
                    Proyecto = t.Proyecto!.Nombre,
                    Titulo = t.Titulo,
                    Descripcion = t.Descripcion,
                    IdAsignado = t.IdAsignado,
                    Asignado = t.Asignado != null ? t.Asignado.Nombre : null,
                    IdEstado = t.IdEstado,
                    Estado = t.Estado!.Nombre,

                    IdPrioridad = t.IdPrioridad,
                    Prioridad = t.Prioridad!.Nombre,
                    FechaCreacion = t.FechaCreacion,
                    FechaVencimiento = t.FechaVencimiento
                })
                .FirstOrDefaultAsync();
            // Retornar la tarea encontrada o null si no existe
            return tarea;
        }

        // Verificar si existe un proyecto activo
        public async Task<bool> ExisteProyectoActivoAsync(int idProyecto)
        {
            // Verificar si existe un proyecto con el ID proporcionado y que esté activo
            return await _context.Proyectos.AnyAsync(p =>
                p.Id == idProyecto &&
                p.Estado!.Nombre == "Activo" &&
                p.Estado.EntidadAplicacion == "Proyecto");
        }

        // Verificar si existe una prioridad
        public async Task<bool> ExistePrioridadAsync(int idPrioridad)
        {
            // Verificar si existe una prioridad con el ID proporcionado
            return await _context.Prioridades.AnyAsync(p =>
                p.Id == idPrioridad);
        }

        // Verificar si existe un estado válido para tareas
        public async Task<bool> ExisteEstadoTareaAsync(int idEstado)
        {
            // Verificar si existe un estado con el ID proporcionado y que corresponda a una tarea
            return await _context.Estados.AnyAsync(e =>
                e.Id == idEstado &&
                e.EntidadAplicacion == "Tarea");
        }

        // Verificar si un usuario puede ser asignado a un proyecto
        public async Task<bool> UsuarioPuedeSerAsignadoAsync(int idUsuario, int idProyecto)
        {
            // Verificar si el usuario existe, está activo y pertenece al proyecto
            return await _context.ProyectoUsuarios.AnyAsync(pu =>
                pu.IdUsuario == idUsuario &&
                pu.IdProyecto == idProyecto &&
                pu.Usuario!.Activo);
        }

        // Verificar si un usuario tiene acceso a un proyecto
        public async Task<bool> UsuarioTieneAccesoProyectoAsync(int idProyecto, int idUsuario)
        {
            // Verificar si el usuario tiene acceso al proyecto a través de la tabla ProyectoUsuarios
            return await _context.ProyectoUsuarios.AnyAsync(pu =>
                pu.IdProyecto == idProyecto &&
                pu.IdUsuario == idUsuario);
        }

        // Crear una tarea
        public async Task<TareaRespuestaDTO> CrearTareaAsync(TareaCrearDTO datos)
        {
            // Obtener el estado "Pendiente" para asignarlo a la nueva tarea
            var estado = await _context.Estados.FirstAsync(e =>
                e.Nombre == "Pendiente" &&
                e.EntidadAplicacion == "Tarea");
            // Crear una nueva instancia de Tarea con los datos proporcionados y el estado "Pendiente"
            var tarea = new Tarea
            {
                IdProyecto = datos.IdProyecto,
                Titulo = datos.Titulo,
                Descripcion = datos.Descripcion,
                IdAsignado = datos.IdAsignado,
                IdEstado = estado.Id,
                IdPrioridad = datos.IdPrioridad,
                FechaCreacion = DateTime.Now,
                FechaVencimiento = datos.FechaVencimiento
            };
            // Agregar la nueva tarea al contexto y guardar los cambios en la base de datos
            _context.Tareas.Add(tarea);
            // Guardar los cambios en la base de datos
            await _context.SaveChangesAsync();
            // Recuperar la tarea recién creada y devolverla como respuesta
            return await ObtenerTareaPorIdAsync(tarea.Id)
                ?? throw new InvalidOperationException(
                    "No se pudo recuperar la tarea creada.");
        }

        // Actualizar una tarea
        public async Task<TareaRespuestaDTO?> ActualizarTareaAsync(
            int id,
            TareaActualizarDTO datos)
        {
            // Buscar la tarea por su ID
            var tarea = await _context.Tareas.FindAsync(id);
            // Si la tarea no existe, devolver null
            if (tarea == null)
                return null;
            // Actualizar los campos de la tarea con los datos proporcionados
            tarea.Titulo = datos.Titulo;
            tarea.Descripcion = datos.Descripcion;
            tarea.IdAsignado = datos.IdAsignado;
            tarea.IdEstado = datos.IdEstado;
            tarea.IdPrioridad = datos.IdPrioridad;
            tarea.FechaVencimiento = datos.FechaVencimiento;
            //  Guardar los cambios en la base de datos
            await _context.SaveChangesAsync();
            // Recuperar la tarea actualizada y devolverla como respuesta
            return await ObtenerTareaPorIdAsync(id);
        }

        // Cancelar una tarea
        public async Task<bool> CancelarTareaAsync(int id)
        {
            // Buscar la tarea por su ID
            var tarea = await _context.Tareas.FindAsync(id);
            // Si la tarea no existe, devolver false
            if (tarea == null)
                return false;
            // Obtener el estado "Cancelada" para asignarlo a la tarea
            var estadoCancelado = await _context.Estados.FirstAsync(e =>
                e.Nombre == "Cancelada" &&
                e.EntidadAplicacion == "Tarea");
            // Cambiar el estado de la tarea a "Cancelada"
            tarea.IdEstado = estadoCancelado.Id;
            // Guardar los cambios en la base de datos
            await _context.SaveChangesAsync();
            // Devolver true indicando que la tarea fue cancelada exitosamente
            return true;
        }
    }
}
