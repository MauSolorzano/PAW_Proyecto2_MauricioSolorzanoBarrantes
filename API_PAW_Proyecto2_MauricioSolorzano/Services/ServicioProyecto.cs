
using API_PAW_Proyecto2_MauricioSolorzano.Data;
using API_PAW_Proyecto2_MauricioSolorzano.DTOs.Proyectos;
using API_PAW_Proyecto2_MauricioSolorzano.DTOs.ProyectoUsuarios;
using API_PAW_Proyecto2_MauricioSolorzano.Models;
using Microsoft.EntityFrameworkCore;

namespace API_PAW_Proyecto2_MauricioSolorzano.Services
{
    public class ServicioProyectos
    {
        // Instancia de ApplicationDbContext para interactuar con la base de datos
        private readonly ApplicationDbContext _context;
        // Constructor que recibe ApplicationDbContext como parámetro
        public ServicioProyectos(ApplicationDbContext context)
        {
            _context = context;
        }

        // Obtener todos los proyectos
        public async Task<List<ProyectoRespuestaDTO>> ObtenerProyectosAsync()
        {
            // Consultar todos los proyectos y mapearlos a ProyectoRespuestaDTO
            var proyectos = await _context.Proyectos
                .Include(p => p.Estado)
                .Include(p => p.Responsable)
                .Select(p => new ProyectoRespuestaDTO
                {
                    Id = p.Id,
                    Nombre = p.Nombre,
                    Descripcion = p.Descripcion,
                    FechaInicio = p.FechaInicio,
                    FechaFinEstimada = p.FechaFinEstimada,
                    Estado = p.Estado!.Nombre,
                    IdResponsable = p.IdResponsable,
                    Responsable = p.Responsable!.Nombre,
                    FechaCreacion = p.FechaCreacion
                })
                .ToListAsync();
            // Devolver la lista de proyectos
            return proyectos;
        }

        // Obtener proyectos asignados a un usuario
        public async Task<List<ProyectoRespuestaDTO>> ObtenerProyectosPorUsuarioAsync(int idUsuario)
        {
            // 
            var proyectos = await _context.Proyectos
                .Where(p => p.ProyectosUsuarios.Any(pu => pu.IdUsuario == idUsuario))
                .Include(p => p.Estado)
                .Include(p => p.Responsable)
                .Select(p => new ProyectoRespuestaDTO
                {
                    Id = p.Id,
                    Nombre = p.Nombre,
                    Descripcion = p.Descripcion,
                    FechaInicio = p.FechaInicio,
                    FechaFinEstimada = p.FechaFinEstimada,
                    Estado = p.Estado!.Nombre,
                    IdResponsable = p.IdResponsable,
                    Responsable = p.Responsable!.Nombre,
                    FechaCreacion = p.FechaCreacion
                })
                .ToListAsync();
            //Retornar los proyectos
            return proyectos;
        }

        // Obtener un proyecto por su ID
        public async Task<ProyectoRespuestaDTO?> ObtenerProyectoPorIdAsync(int id)
        {
            // Consultar el proyecto por su ID y mapearlo a ProyectoRespuestaDTO
            var proyecto = await _context.Proyectos
                .Include(p => p.Estado)
                .Include(p => p.Responsable)
                .FirstOrDefaultAsync(p => p.Id == id);
            // Si no se encuentra el proyecto, retornar null
            if (proyecto == null)
                return null;
            // Mapear el proyecto a ProyectoRespuestaDTO y retornarlo
            return new ProyectoRespuestaDTO
            {
                Id = proyecto.Id,
                Nombre = proyecto.Nombre,
                Descripcion = proyecto.Descripcion,
                FechaInicio = proyecto.FechaInicio,
                FechaFinEstimada = proyecto.FechaFinEstimada,
                Estado = proyecto.Estado!.Nombre,
                IdResponsable = proyecto.IdResponsable,
                Responsable = proyecto.Responsable!.Nombre,
                FechaCreacion = proyecto.FechaCreacion
            };
        }

        // Verificar si existe un responsable activo
        public async Task<bool> ExisteResponsableAsync(int idResponsable)
        {
            //Retorna true si existe un usuario con el id proporcionado y está activo, de lo contrario retorna false
            return await _context.Usuarios.AnyAsync(u =>
                u.Id == idResponsable && u.Activo);
        }

        // Verificar si un usuario tiene acceso a un proyecto
        public async Task<bool> UsuarioTieneAccesoAsync(int idProyecto, int idUsuario)
        {
            // Retorna true si el usuario tiene acceso al proyecto, de lo contrario retorna false
            return await _context.ProyectoUsuarios.AnyAsync(pu =>
                pu.IdProyecto == idProyecto &&
                pu.IdUsuario == idUsuario);
        }

        // Crear un proyecto
        public async Task<ProyectoRespuestaDTO> CrearProyectoAsync(ProyectoCrearDTO datos)
        {
            // Obtener el estado "Activo" para asignarlo al nuevo proyecto
            var estado = await _context.Estados.FirstAsync(e =>
                e.Nombre == "Activo" &&
                e.EntidadAplicacion == "Proyecto");
            // Crear una nueva instancia de Proyecto con los datos proporcionados
            var proyecto = new Proyecto
            {
                Nombre = datos.Nombre,
                Descripcion = datos.Descripcion,
                FechaInicio = datos.FechaInicio,
                FechaFinEstimada = datos.FechaFinEstimada,
                IdEstado = estado.Id,
                IdResponsable = datos.IdResponsable,
                FechaCreacion = DateTime.Now
            };
            // Agregar el proyecto a la base de datos
            _context.Proyectos.Add(proyecto);
            //  Guardar los cambios en la base de datos
            await _context.SaveChangesAsync();

            // Asignar automáticamente al responsable
            var asignacion = new ProyectoUsuario
            {
                IdProyecto = proyecto.Id,
                IdUsuario = datos.IdResponsable,
                FechaAsignacion = DateTime.Now
            };
            // Agregar la asignación a la base de datos
            _context.ProyectoUsuarios.Add(asignacion);
            // Guardar los cambios en la base de datos
            await _context.SaveChangesAsync();
            // Retornar el proyecto creado o lanzar una excepción si no se pudo recuperar
            return await ObtenerProyectoPorIdAsync(proyecto.Id)
                ?? throw new InvalidOperationException("No se pudo recuperar el proyecto creado.");
        }

        // Actualizar un proyecto
        public async Task<ProyectoRespuestaDTO?> ActualizarProyectoAsync(int id, ProyectoActualizarDTO datos)
        {
            // Buscar el proyecto por su ID
            var proyecto = await _context.Proyectos.FindAsync(id);
            // Si no se encuentra el proyecto, retornar null
            if (proyecto == null)
                return null;
            // Actualizar los campos del proyecto con los datos proporcionados
            proyecto.Nombre = datos.Nombre;
            proyecto.Descripcion = datos.Descripcion;
            proyecto.FechaInicio = datos.FechaInicio;
            proyecto.FechaFinEstimada = datos.FechaFinEstimada;
            proyecto.IdResponsable = datos.IdResponsable;
            // Guardar los cambios en la base de datos
            await _context.SaveChangesAsync();

            // Asegurar que el nuevo responsable esté asignado al proyecto
            var asignacionExiste = await UsuarioTieneAccesoAsync(id, datos.IdResponsable);
            // Si el responsable no está asignado, crear una nueva asignación
            if (!asignacionExiste)
            {
                // Crear una nueva instancia de ProyectoUsuario para asignar al responsable
                var asignacion = new ProyectoUsuario
                {
                    IdProyecto = id,
                    IdUsuario = datos.IdResponsable,
                    FechaAsignacion = DateTime.Now
                };
                // Agregar la asignación a la base de datos
                _context.ProyectoUsuarios.Add(asignacion);
                // Guardar los cambios en la base de datos
                await _context.SaveChangesAsync();
            }
            // Retornar el proyecto actualizado o lanzar una excepción si no se pudo recuperar
            return await ObtenerProyectoPorIdAsync(id);
        }

        // Cerrar un proyecto
        public async Task<bool> CerrarProyectoAsync(int id)
        {
            // Buscar el proyecto por su ID
            var proyecto = await _context.Proyectos.FindAsync(id);
            // Si no se encuentra el proyecto, retornar false
            if (proyecto == null)
                return false;
            // Obtener el estado "Cerrado" para asignarlo al proyecto
            var estadoCerrado = await _context.Estados.FirstAsync(e =>
                e.Nombre == "Cerrado" &&
                e.EntidadAplicacion == "Proyecto");
            //  Actualizar el estado del proyecto a "Cerrado"
            proyecto.IdEstado = estadoCerrado.Id;
            //  Guardar los cambios en la base de datos
            await _context.SaveChangesAsync();
            // Retornar true indicando que el proyecto se cerró correctamente
            return true;
        }



        // Obtener los usuarios asignados a un proyecto
        public async Task<List<ProyectoUsuarioRespuestaDTO>> ObtenerUsuariosPorProyectoAsync(int idProyecto)
        {
            // Consultar los usuarios asignados al proyecto y mapearlos a ProyectoUsuarioRespuestaDTO
            var usuarios = await _context.ProyectoUsuarios
                .Where(pu => pu.IdProyecto == idProyecto && pu.Usuario!.Activo)
                .Select(pu => new ProyectoUsuarioRespuestaDTO
                {
                    Id = pu.Usuario!.Id,
                    Nombre = pu.Usuario.Nombre,
                    Email = pu.Usuario.Email
                })
                .ToListAsync();
            // Retornar la lista de usuarios asignados al proyecto
            return usuarios;
        }

    }
}
