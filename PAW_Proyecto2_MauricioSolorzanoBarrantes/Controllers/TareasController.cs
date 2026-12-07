
using PAW_Proyecto2_MauricioSolorzanoBarrantes.Models.Proyectos;
using PAW_Proyecto2_MauricioSolorzanoBarrantes.Models.Tareas;
using PAW_Proyecto2_MauricioSolorzanoBarrantes.Servicio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace PAW_Proyecto2_MauricioSolorzanoBarrantes.Controllers
{
    [Filtros.Autorizacion]
    public class TareasController : Controller
    {
        private readonly ServicioApi servicioApi;

        public TareasController()
        {
            servicioApi = new ServicioApi();
        }
        //Lista de tareas
        public async Task<ActionResult> Index()
        {
            // Obtener el token de la sesión
            try
            {
                // Obtener el token de la sesión
                string token = Session["Token"].ToString();
                // Llamar al servicio para obtener la lista de tareas
                var tareas = await servicioApi.ObtenerAsync<List<TareaModelo>>(
                    "api/Tarea",
                    token
                );
                // Devolver la vista con la lista de tareas obtenida
                return View(tareas ?? new List<TareaModelo>());
            }
            catch (Exception ex)
            {
                // Manejar cualquier excepción que ocurra durante la obtención de tareas
                TempData["Error"] = "No fue posible cargar las tareas: " + ex.Message;
                // Devolver una vista vacía en caso de error
                return View(new List<TareaModelo>());
            }
        }



        [HttpGet]
        [Filtros.Autorizacion("Administrador")]
        public async Task<ActionResult> Crear()
        {
            // Crear un nuevo modelo de formulario de tarea
            TareaFormularioModelo modelo = new TareaFormularioModelo();
            // Cargar los proyectos y prioridades para el formulario
            await CargarProyectos(modelo);
            await CargarPrioridades(modelo);
            // Devolver la vista con el modelo cargado
            return View(modelo);
        }

        private async Task CargarProyectos(TareaFormularioModelo modelo)
        {
            // Obtener el token de la sesión
            string token = Session["Token"].ToString();
            // Llamar al servicio para obtener la lista de proyectos
            var proyectos = await servicioApi.ObtenerAsync<List<ProyectoModelo>>(
                "api/Proyectos", token);
            // Filtrar los proyectos activos y convertirlos en una lista de SelectListItem para el formulario
            modelo.ListaProyectos = proyectos
                .Where(p => p.Estado == "Activo")
                .Select(p => new SelectListItem
                {
                    Value = p.Id.ToString(),
                    Text = p.Nombre
                }).ToList();
        }

        private async Task CargarPrioridades(TareaFormularioModelo modelo)
        {
            // Obtener el token de la sesión
            string token = Session["Token"].ToString();
            // Llamar al servicio para obtener la lista de prioridades
            var prioridades = await servicioApi.ObtenerAsync<List<PrioridadModelo>>(
                "api/Prioridades", token);
            // Convertir las prioridades en una lista de SelectListItem para el formulario
            modelo.ListaPrioridades = prioridades
                .Select(p => new SelectListItem
                {
                    Value = p.Id.ToString(),
                    Text = p.Nombre
                }).ToList();
        }



        [HttpGet]
        [Filtros.Autorizacion("Administrador")]
        public async Task<JsonResult> ObtenerUsuariosPorProyecto(int idProyecto)
        {
            // Obtener el token de la sesión y llamar al servicio para obtener los usuarios del proyecto especificado
            try
            {
                // Obtener el token de la sesión
                string token = Session["Token"].ToString();
                // Llamar al servicio para obtener la lista de usuarios del proyecto
                var usuarios = await servicioApi.ObtenerAsync<List<UsuarioProyectoModelo>>(
                    "api/Proyectos/" + idProyecto + "/Usuarios", token);
                // Devolver la lista de usuarios como JSON
                return Json(usuarios, JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {
                // Manejar cualquier excepción que ocurra durante la obtención de usuarios y devolver un mensaje de error como JSON
                return Json(
                    new { mensaje = "No fue posible consultar los usuarios del proyecto." },
                    JsonRequestBehavior.AllowGet
                );
            }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [Filtros.Autorizacion("Administrador")]
        public async Task<ActionResult> Crear(TareaFormularioModelo modelo)
        {
            // Validar el modelo recibido desde el formulario
            if (!ModelState.IsValid)
            {
                // Si el modelo no es válido, recargar los proyectos y prioridades para el formulario
                await CargarProyectos(modelo);
                await CargarPrioridades(modelo);
                // Si se seleccionó un proyecto, cargar los usuarios correspondientes
                if (modelo.IdProyecto > 0)
                {
                    // Cargar los usuarios del proyecto seleccionado
                    await CargarUsuarios(modelo);
                }
                // Devolver la vista con el modelo para que el usuario pueda corregir los errores
                return View(modelo);
            }

            try
            {
                // Obtener el token de la sesión y llamar al servicio para registrar la nueva tarea
                string token = Session["Token"].ToString();
                // Registrar la tarea utilizando el servicio API
                var tarea = await servicioApi.RegistrarAsync<TareaModelo>(
                    "api/Tarea",
                    modelo,
                    token
                );
                // Guardar un mensaje de éxito en TempData para mostrarlo después de la redirección
                TempData["Mensaje"] = "La tarea se registró correctamente.";
                // Redirigir al usuario a la acción Index para mostrar la lista de tareas
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                // Manejar cualquier excepción que ocurra durante el registro de la tarea y agregar un error al ModelState
                ModelState.AddModelError("", "No fue posible registrar la tarea: " + ex.Message);
                // Recargar los proyectos y prioridades para el formulario
                await CargarProyectos(modelo);
                await CargarPrioridades(modelo);
                // Si se seleccionó un proyecto, cargar los usuarios correspondientes
                if (modelo.IdProyecto > 0)
                {
                    // Cargar los usuarios del proyecto seleccionado
                    await CargarUsuarios(modelo);
                }
                // Devolver la vista con el modelo para que el usuario pueda corregir los errores
                return View(modelo);
            }
        }
        // Método privado para cargar los usuarios de un proyecto específico en el modelo del formulario
        private async Task CargarUsuarios(TareaFormularioModelo modelo)
        {
            // Obtener el token de la sesión
            string token = Session["Token"].ToString();
            // Llamar al servicio para obtener la lista de usuarios del proyecto especificado
            var usuarios = await servicioApi.ObtenerAsync<List<UsuarioProyectoModelo>>(
                "api/Proyectos/" + modelo.IdProyecto + "/Usuarios",
                token
            );
            // Convertir los usuarios en una lista de SelectListItem para el formulario y asignarla al modelo
            modelo.ListaUsuarios = usuarios
                .Select(u => new SelectListItem
                {
                    Value = u.Id.ToString(),
                    Text = u.Nombre
                }).ToList();
        }

        // Método privado para cargar los estados de las tareas en el modelo de edición
        private async Task CargarEstados(TareaEditarModelo modelo)
        {
            // Obtener el token de la sesión
            string token = Session["Token"].ToString();
            // Llamar al servicio para obtener la lista de estados de tareas
            var estados = await servicioApi.ObtenerAsync<List<EstadoTareaModelo>>(
                "api/Estados?entidad=Tarea",
                token
            );
            // Convertir los estados en una lista de SelectListItem para el formulario y asignarla al modelo
            modelo.ListaEstados = estados
                .Select(e => new SelectListItem
                {
                    Value = e.Id.ToString(),
                    Text = e.Nombre
                }).ToList();
        }
        // Método privado para cargar las prioridades de las tareas en el modelo de edición
        private async Task CargarPrioridadesEdicion(TareaEditarModelo modelo)
        {
            // Obtener el token de la sesión
            string token = Session["Token"].ToString();
            // Llamar al servicio para obtener la lista de prioridades de tareas
            var prioridades = await servicioApi.ObtenerAsync<List<PrioridadModelo>>(
                "api/Prioridades",
                token
            );
            // Convertir las prioridades en una lista de SelectListItem para el formulario y asignarla al modelo
            modelo.ListaPrioridades = prioridades
                .Select(p => new SelectListItem
                {
                    Value = p.Id.ToString(),
                    Text = p.Nombre
                }).ToList();
        }
        // Método privado para cargar los usuarios de un proyecto específico en el modelo de edición
        private async Task CargarUsuariosEdicion(TareaEditarModelo modelo)
        {
            // Obtener el token de la sesión
            string token = Session["Token"].ToString();
            // Llamar al servicio para obtener la lista de usuarios del proyecto especificado
            var usuarios = await servicioApi.ObtenerAsync<List<UsuarioProyectoModelo>>(
                "api/Proyectos/" + modelo.IdProyecto + "/Usuarios",
                token
            );
            // Convertir los usuarios en una lista de SelectListItem para el formulario y asignarla al modelo
            modelo.ListaUsuarios = usuarios
                .Select(u => new SelectListItem
                {
                    Value = u.Id.ToString(),
                    Text = u.Nombre
                }).ToList();
        }
        // Acción para mostrar el formulario de edición de una tarea específica
        [HttpGet]
        [Filtros.Autorizacion("Administrador")]
        public async Task<ActionResult> Editar(int id)
        {
            try
            {
                // Obtener el token de la sesión
                string token = Session["Token"].ToString();
                // Llamar al servicio para obtener los detalles de la tarea específica
                var tarea = await servicioApi.ObtenerAsync<TareaModelo>(
                    "api/Tarea/" + id,
                    token
                );
                // Verificar si la tarea existe
                if (tarea == null)
                {
                    return HttpNotFound();
                }

                // Crear el modelo para el formulario
                var modelo = new TareaEditarModelo
                {
                    Id = tarea.Id,
                    IdProyecto = tarea.IdProyecto,
                    NombreProyecto = tarea.Proyecto,
                    Titulo = tarea.Titulo,
                    Descripcion = tarea.Descripcion,
                    IdAsignado = tarea.IdAsignado,
                    IdEstado = tarea.IdEstado,
                    IdPrioridad = tarea.IdPrioridad,
                    FechaVencimiento = tarea.FechaVencimiento
                };

                // Cargar las listas desplegables
                await CargarEstados(modelo);
                await CargarPrioridadesEdicion(modelo);
                await CargarUsuariosEdicion(modelo);

                // Seleccionar el estado actual
                var estadoSeleccionado = modelo.ListaEstados
                    .FirstOrDefault(e => e.Value == modelo.IdEstado.ToString());

                if (estadoSeleccionado != null)
                {
                    estadoSeleccionado.Selected = true;
                }

                // Seleccionar la prioridad actual
                var prioridadSeleccionada = modelo.ListaPrioridades
                    .FirstOrDefault(p => p.Value == modelo.IdPrioridad.ToString());

                if (prioridadSeleccionada != null)
                {
                    prioridadSeleccionada.Selected = true;
                }

                // Seleccionar el usuario asignado actualmente
                var usuarioSeleccionado = modelo.ListaUsuarios
                    .FirstOrDefault(u => u.Value == modelo.IdAsignado.ToString());

                if (usuarioSeleccionado != null)
                {
                    usuarioSeleccionado.Selected = true;
                }


                return View(modelo);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "No fue posible cargar la tarea: " + ex.Message;
                return RedirectToAction("Index");
            }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [Filtros.Autorizacion("Administrador")]
        public async Task<ActionResult> Editar(int id, TareaEditarModelo modelo)
        {
            //Verificar si el id de la tarea coincide con el id del modelo recibido desde el formulario
            if (id != modelo.Id)
            {
                return HttpNotFound();
            }
            // Validar el modelo recibido desde el formulario
            if (!ModelState.IsValid)
            {
                // Si el modelo no es válido, recargar los estados, prioridades y usuarios para el formulario
                await CargarEstados(modelo);
                await CargarPrioridadesEdicion(modelo);
                await CargarUsuariosEdicion(modelo);
                // Devolver la vista con el modelo para que el usuario pueda corregir los errores
                return View(modelo);
            }

            try
            {
                // Obtener el token de la sesión y llamar al servicio para actualizar la tarea
                string token = Session["Token"].ToString();
                // Actualizar la tarea utilizando el servicio API
                var tarea = await servicioApi.ActualizarAsync<TareaModelo>(
                    "api/Tarea/" + id,
                    modelo,
                    token
                );
                // Guardar un mensaje de éxito en TempData para mostrarlo después de la redirección
                TempData["Mensaje"] = "La tarea se actualizó correctamente.";
                // Redirigir al usuario a la acción Index para mostrar la lista de tareas
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                // Manejar cualquier excepción que ocurra durante la actualización de la tarea y agregar un error al ModelState
                ModelState.AddModelError(
                    "",
                    "No fue posible actualizar la tarea: " + ex.Message
                );
                // Recargar los estados, prioridades y usuarios para el formulario
                await CargarEstados(modelo);
                await CargarPrioridadesEdicion(modelo);
                await CargarUsuariosEdicion(modelo);
                // Devolver la vista con el modelo para que el usuario pueda corregir los errores
                return View(modelo);
            }
        }
        // Acción para cancelar una tarea específica

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Filtros.Autorizacion("Administrador")]
        public async Task<ActionResult> Cancelar(int id)
        {
            // Intentar cancelar la tarea utilizando el servicio API
            try
            {
                // Obtener el token de la sesión
                string token = Session["Token"].ToString();
                // Llamar al servicio para eliminar la tarea específica
                await servicioApi.EliminarAsync<object>(
                    "api/Tarea/" + id,
                    token
                );
                //  Guardar un mensaje de éxito en TempData para mostrarlo después de la redirección
                TempData["Mensaje"] = "La tarea se canceló correctamente.";
            }
            catch (Exception ex)
            {
                // Manejar cualquier excepción que ocurra durante la cancelación de la tarea y guardar un mensaje de error en TempData
                TempData["Error"] = "No fue posible cancelar la tarea: " + ex.Message;
            }
            // Redirigir al usuario a la acción Index para mostrar la lista de tareas
            return RedirectToAction("Index");
        }

    }
}
