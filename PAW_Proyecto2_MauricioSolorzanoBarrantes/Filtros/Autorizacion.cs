using System;
using System.Web;
using System.Web.Mvc;

namespace PAW_Proyecto2_MauricioSolorzanoBarrantes.Filtros
{
    public class Autorizacion : AuthorizeAttribute
    {
        private readonly string rolRequerido;

        public Autorizacion(string rol = null)
        {
            rolRequerido = rol;
        }

        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {
            // Comprobar si existe una sesión activa
            if (httpContext.Session["Token"] == null)
            {
                return false;
            }

            // Comprobar la expiración del JWT
            object expiracion = httpContext.Session["Expiracion"];
            // Si no hay expiración, considerar que el token es inválido
            if (expiracion == null)
            {
                return false;
            }
            // Convertir la expiración a DateTime y compararla con la fecha actual
            DateTime fechaExpiracion = Convert.ToDateTime(expiracion);
            // Si la fecha de expiración es menor o igual a la fecha actual, el token ha expirado
            if (fechaExpiracion <= DateTime.UtcNow)
            {
                return false;
            }

            // Comprobar el rol cuando se requiere uno específico
            if (!string.IsNullOrWhiteSpace(rolRequerido))
            {
                // Obtener el rol del usuario desde la sesión
                string rolUsuario = httpContext.Session["Rol"] as string;
                // Si el rol del usuario no coincide con el rol requerido, denegar el acceso
                if (rolUsuario != rolRequerido)
                {
                    // Denegar el acceso si el rol del usuario no coincide con el rol requerido
                    return false;
                }
            }
            // Si todas las comprobaciones pasan, permitir el acceso
            return true;
        }

        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            // Si no existe una sesión, redirigir al login
            if (filterContext.HttpContext.Session["Token"] == null)
            {
                // Redirigir al usuario a la página de inicio de sesión
                filterContext.Result = new RedirectToRouteResult(
                    new System.Web.Routing.RouteValueDictionary
                    {
                        { "controller", "Autenticacion" },
                        { "action", "Login" }
                    }
                );
            }
            else
            {
                // Si existe sesión pero no tiene permisos, mostrar acceso denegado
                filterContext.Result = new HttpStatusCodeResult(403, "No tiene permisos para acceder a esta página.");
            }
        }
    }
}
