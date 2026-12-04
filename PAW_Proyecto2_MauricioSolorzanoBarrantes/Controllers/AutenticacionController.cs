using PAW_Proyecto2_MauricioSolorzanoBarrantes.Models.Cuenta;
using PAW_Proyecto2_MauricioSolorzanoBarrantes.Servicio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace PAW_Proyecto2_MauricioSolorzanoBarrantes.Controllers
{
    [AllowAnonymous]

    public class AutenticacionController : Controller
    {
        private readonly ServicioApi servicioApi;

        public AutenticacionController()
        {
            servicioApi = new ServicioApi();
        }

        // Mostrar formulario de inicio de sesión
        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }

        // Procesar inicio de sesión
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Login(LoginModelo modelo)
        {
            // Validar el modelo
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }
            // try-catch para manejar posibles errores al llamar al servicio de autenticación
            try
            {
                // Llamar al servicio de autenticación para iniciar sesión
                var respuesta = await servicioApi.RegistrarAsync<LoginRespuestaModelo>(
                    "api/Autenticacion/login",
                    modelo
                );
                // Validar la respuesta del servicio
                if (respuesta == null || string.IsNullOrWhiteSpace(respuesta.Token))
                {
                    //  Agregar un error al ModelState si la respuesta es nula o el token está vacío
                    ModelState.AddModelError("", "No se pudo iniciar sesión.");
                    return View(modelo);
                }

                // Guardar información del usuario en Session
                Session["Token"] = respuesta.Token;
                Session["IdUsuario"] = respuesta.IdUsuario;
                Session["Nombre"] = respuesta.Nombre;
                Session["Email"] = respuesta.Email;
                Session["Rol"] = respuesta.Rol;
                Session["Expiracion"] = respuesta.Expiracion;
                // Redirigir al usuario a la página principal después de iniciar sesión
                return RedirectToAction("Index", "Dashboard");
            }
            // Manejar excepciones y errores de conexión
            catch (Exception)
            {
                ModelState.AddModelError(
                    "",
                    "No fue posible iniciar sesión. Verifique sus credenciales o la conexión con el servidor."
                );

                return View(modelo);
            }
        }

        // Cerrar sesión
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Logout()
        {
            // Limpiar la sesión del usuario
            Session.Clear();
            // Abandonar la sesión para liberar recursos
            Session.Abandon();
            // Redirigir al usuario a la página de inicio de sesión después de cerrar sesión
            return RedirectToAction("Login", "Autenticacion");
        }
    }
}