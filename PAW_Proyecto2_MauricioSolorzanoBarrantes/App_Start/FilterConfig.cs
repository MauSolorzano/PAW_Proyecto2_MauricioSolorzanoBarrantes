using PAW_Proyecto2_MauricioSolorzanoBarrantes.Filtros;
using System.Web;
using System.Web.Mvc;

namespace PAW_Proyecto2_MauricioSolorzanoBarrantes
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
            filters.Add(new Autorizacion());

        }
    }
}
