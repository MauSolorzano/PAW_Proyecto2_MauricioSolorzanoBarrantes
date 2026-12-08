
using PAW_Proyecto2_MauricioSolorzanoBarrantes.Models.Proyectos;
using PAW_Proyecto2_MauricioSolorzanoBarrantes.Models.Usuarios;
using PAW_Proyecto2_MauricioSolorzanoBarrantes.Servicio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace PAW_Proyecto2_MauricioSolorzanoBarrantes.Controllers
{
    public class ProyectosController : Controller
    {
        private readonly ServicioApi servicioApi;

        public ProyectosController()
        {
            servicioApi = new ServicioApi();
        }
        // lista de proyectos
        public async Task<ActionResult> Index()
        {
            //Try catch para manejar errores al consultar los proyectos
            try
            {
                // Obtener el token de la sesión
                string token = Session["Token"] as string;
                // Llamar al servicio API para obtener la lista de proyectos
                List<ProyectoModelo> proyectos =
                    await servicioApi.ObtenerAsync<List<ProyectoModelo>>(
                        "api/Proyectos", token);
                // Si la lista de proyectos es nula, inicializarla como una lista vacía
                if (proyectos == null)
                {
                    // Inicializar la lista de proyectos como una lista vacía
                    proyectos = new List<ProyectoModelo>();
                }
                // Devolver la vista con la lista de proyectos
                return View(proyectos);
            }
            catch (Exception)
            {
                // Si ocurre un error al consultar los proyectos, mostrar un mensaje de error y devolver una lista vacía
                TempData["Error"] = "No se pudieron consultar los proyectos.";
                // Devolver la vista con una lista vacía
                return View(new List<ProyectoModelo>());
            }
        }


        //Crear un proyecto
        [HttpGet]
        [Filtros.Autorizacion("Administrador")]
        public async Task<ActionResult> Crear()
        {
            //Try catch para manejar errores al consultar los usuarios disponibles
            try
            {
                // Obtener el token de la sesión
                string token = Session["Token"] as string;
                // Llamar al servicio API para obtener la lista de usuarios disponibles
                var usuarios = await servicioApi.ObtenerAsync<List<UsuarioModelo>>(
                    "api/Usuarios", token);
                // Crear un modelo para el formulario de creación de proyectos
                var modelo = new ProyectoFormularioModelo
                {
                    // Asignar la lista de usuarios disponibles al modelo, si es nula asignar una lista vacía
                    UsuariosDisponibles = usuarios ?? new List<UsuarioModelo>(),
                    // Asignar la fecha de inicio del proyecto como la fecha actual
                    FechaInicio = DateTime.Today
                };
                // Devolver la vista con el modelo
                return View(modelo);
            }
            catch (Exception)
            {
                // Si ocurre un error al consultar los usuarios disponibles, mostrar un mensaje de error y redirigir a la acción Index
                TempData["Error"] = "No se pudieron consultar los usuarios disponibles.";

                return RedirectToAction("Index");
            }
        }

        // Consultar los usuarios para el formulario de proyectos
        private async Task CargarUsuarios(ProyectoFormularioModelo modelo)
        {
            // Obtener el token de la sesión
            string token = Session["Token"] as string;
            // Llamar al servicio API para obtener la lista de usuarios disponibles
            var usuarios = await servicioApi.ObtenerAsync<List<UsuarioModelo>>(
                "api/Usuarios", token);
            // Asignar la lista de usuarios disponibles al modelo, si es nula asignar una lista vacía
            modelo.UsuariosDisponibles = usuarios ?? new List<UsuarioModelo>();
        }


        // POST: Proyectos/Crear
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Filtros.Autorizacion("Administrador")]
        public async Task<ActionResult> Crear(ProyectoFormularioModelo modelo)
        {
            // Validar el modelo recibido desde el formulario
            if (!ModelState.IsValid)
            {
                await CargarUsuarios(modelo);
                return View(modelo);
            }

            try
            {
                // Obtener el token de la sesión
                string token = Session["Token"] as string;

                // Preparar los datos que recibirá la API
                var datos = new
                {
                    Nombre = modelo.Nombre,
                    Descripcion = modelo.Descripcion,
                    FechaInicio = modelo.FechaInicio,
                    FechaFinEstimada = modelo.FechaFinEstimada,
                    IdResponsable = modelo.IdResponsable,
                    IdsUsuariosAsignados = modelo.IdsUsuariosAsignados
                };

                // Enviar los datos a la API
                var respuesta = await servicioApi.RegistrarAsync<ProyectoModelo>(
                    "api/Proyectos",
                    datos,
                    token
                );

                // Mostrar mensaje de éxito
                TempData["Mensaje"] = "El proyecto fue registrado correctamente.";

                return RedirectToAction("Index");
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "No se pudo registrar el proyecto. Verifique los datos ingresados.");

                await CargarUsuarios(modelo);

                return View(modelo);
            }
        }




        // GET: Proyectos/Editar/
        [HttpGet]
        [Filtros.Autorizacion("Administrador")]
        public async Task<ActionResult> Editar(int id)
        {
            try
            {
                // Obtener el token de la sesión
                string token = Session["Token"] as string;

                // Obtener el proyecto seleccionado
                var proyecto = await servicioApi.ObtenerAsync<ProyectoModelo>(
                    "api/Proyectos/" + id, token);

                if (proyecto == null)
                {
                    return HttpNotFound();
                }

                // Crear el modelo con los datos actuales del proyecto
                var modelo = new ProyectoFormularioModelo
                {
                    Nombre = proyecto.Nombre,
                    Descripcion = proyecto.Descripcion,
                    FechaInicio = proyecto.FechaInicio,
                    FechaFinEstimada = proyecto.FechaFinEstimada,
                    IdResponsable = proyecto.IdResponsable
                };

                // Cargar los usuarios disponibles
                await CargarUsuarios(modelo);

                // Obtener los usuarios que ya están asignados al proyecto
                var usuariosAsignados =
                    await servicioApi.ObtenerAsync<List<UsuarioModelo>>(
                        "api/Proyectos/" + id + "/Usuarios", token);

                // Marcar los integrantes actuales como seleccionados
                modelo.IdsUsuariosAsignados = usuariosAsignados?
                    .Select(u => u.Id)
                    .ToList() ?? new List<int>();

                return View(modelo);
            }
            catch (Exception)
            {
                TempData["Error"] = "No se pudo consultar el proyecto seleccionado.";

                return RedirectToAction("Index");
            }
        }




        // POST: Proyectos/Editar/
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Filtros.Autorizacion("Administrador")]
        public async Task<ActionResult> Editar(int id, ProyectoFormularioModelo modelo)
        {
            // Validar el modelo recibido desde el formulario
            if (!ModelState.IsValid)
            {
                // Cargar los usuarios disponibles para el formulario
                await CargarUsuarios(modelo);
                return View(modelo);
            }

            try
            {
                // Obtener el token de la sesión
                string token = Session["Token"] as string;

                // Preparar los datos que recibirá la API
                var datos = new
                {
                    Nombre = modelo.Nombre,
                    Descripcion = modelo.Descripcion,
                    FechaInicio = modelo.FechaInicio,
                    FechaFinEstimada = modelo.FechaFinEstimada,
                    IdResponsable = modelo.IdResponsable,
                    IdsUsuariosAsignados = modelo.IdsUsuariosAsignados
                };

                // Enviar los datos a la API para actualizar el proyecto
                var respuesta = await servicioApi.ActualizarAsync<ProyectoModelo>(
                    "api/Proyectos/" + id,
                    datos,
                    token
                );
                // Mostrar mensaje de éxito
                TempData["Mensaje"] = "El proyecto fue actualizado correctamente.";
                // Redirigir a la acción Index para mostrar la lista de proyectos
                return RedirectToAction("Index");
            }
            catch (Exception)
            {
                // Si ocurre un error al actualizar el proyecto, mostrar un mensaje de error y devolver la vista con el modelo
                ModelState.AddModelError("", "No se pudo actualizar el proyecto. Verifique los datos ingresados.");
                // Cargar los usuarios disponibles para el formulario
                await CargarUsuarios(modelo);
                // Devolver la vista con el modelo para que el usuario pueda corregir los errores
                return View(modelo);
            }
        }

        // POST: Proyectos/Cerrar/
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Filtros.Autorizacion("Administrador")]
        public async Task<ActionResult> Cerrar(int id)
        {
            // Try catch para manejar errores al cerrar el proyecto
            try
            {
                // Obtener el token de la sesión
                string token = Session["Token"] as string;
                // Llamar al servicio API para eliminar el proyecto con el id recibido
                await servicioApi.EliminarAsync<object>(
                    "api/Proyectos/" + id,
                    token
                );
                // Si la eliminación fue exitosa, mostrar un mensaje de éxito y redirigir a la acción Index
                TempData["Mensaje"] = "El proyecto fue cerrado correctamente.";
            }
            catch (Exception)
            {
                // Si ocurre un error al cerrar el proyecto, mostrar un mensaje de error y redirigir a la acción Index
                TempData["Error"] = "No se pudo cerrar el proyecto.";
            }
            // Redirigir a la acción Index para mostrar la lista de proyectos
            return RedirectToAction("Index");
        }

    }
}
