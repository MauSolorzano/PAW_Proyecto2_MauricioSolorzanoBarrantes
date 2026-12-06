
using PAW_Proyecto2_MauricioSolorzanoBarrantes.Models.Tareas;
using PAW_Proyecto2_MauricioSolorzanoBarrantes.Servicio;
using System;
using System.Collections.Generic;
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

    }
}
