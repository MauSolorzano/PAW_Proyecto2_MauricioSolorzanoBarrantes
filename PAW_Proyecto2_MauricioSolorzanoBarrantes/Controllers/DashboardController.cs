
using PAW_Proyecto2_MauricioSolorzanoBarrantes.Filtros;
using PAW_Proyecto2_MauricioSolorzanoBarrantes.Models.Dashboard;
using PAW_Proyecto2_MauricioSolorzanoBarrantes.Servicio;
using System;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace PAW_Proyecto2_MauricioSolorzanoBarrantes.Controllers
{
    [Autorizacion]
    public class DashboardController : Controller
    {
        private readonly ServicioApi servicioApi;

        public DashboardController()
        {
            servicioApi = new ServicioApi();
        }

        // Mostrar indicadores del Dashboard
        public async Task<ActionResult> Index()
        {
            try
            {
                // Obtener el JWT almacenado en Session
                string token = Session["Token"] as string;

                // Consultar los indicadores de la API
                var modelo = await servicioApi.ObtenerAsync<DashboardModelo>(
                    "api/Dashboard",
                    token
                );

                if (modelo == null)
                {
                    TempData["Error"] = "No se pudieron obtener los indicadores.";
                    return View(new DashboardModelo());
                }

                return View(modelo);
            }
            catch (Exception)
            {
                TempData["Error"] = "Ocurrió un error al consultar los indicadores.";
                return View(new DashboardModelo());
            }
        }
    }
}
