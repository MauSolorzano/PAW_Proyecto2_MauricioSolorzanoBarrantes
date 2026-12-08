
using PAW_Proyecto2_MauricioSolorzanoBarrantes.Models.Usuarios;
using PAW_Proyecto2_MauricioSolorzanoBarrantes.Servicio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace PAW_Proyecto2_MauricioSolorzanoBarrantes.Controllers
{
	[Filtros.Autorizacion("Administrador")]
	public class UsuariosController : Controller
	{
		private readonly ServicioApi servicioApi;

		public UsuariosController()
		{
			servicioApi = new ServicioApi();
		}

		// GET: Usuarios
		public async Task<ActionResult> Index()
		{
			try
			{
				string token = Session["Token"].ToString();

				var usuarios = await servicioApi.ObtenerAsync<List<UsuarioModelo>>(
					"api/Usuarios", token);

				return View(usuarios);
			}
			catch (Exception ex)
			{
				TempData["Error"] = "No fue posible cargar los usuarios: " + ex.Message;
				return View(new List<UsuarioModelo>());
			}
		}

		// GET: Usuarios/Crear
		[HttpGet]
		public async Task<ActionResult> Crear()
		{
			var modelo = new UsuarioCrearModelo();

			await CargarRoles(modelo);

			return View(modelo);
		}

		// POST: Usuarios/Crear
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<ActionResult> Crear(UsuarioCrearModelo modelo)
		{
			if (!ModelState.IsValid)
			{
				await CargarRoles(modelo);
				return View(modelo);
			}

			try
			{
				string token = Session["Token"].ToString();

				await servicioApi.RegistrarAsync<UsuarioModelo>(
					"api/Usuarios", modelo, token);

				TempData["Mensaje"] = "Usuario registrado correctamente.";

				return RedirectToAction("Index");
			}
			catch (Exception ex)
			{
				ModelState.AddModelError("", "No fue posible registrar el usuario: " + ex.Message);

				await CargarRoles(modelo);

				return View(modelo);
			}
		}

		// Método para cargar los roles disponibles
		private async Task CargarRoles(UsuarioCrearModelo modelo)
		{
			string token = Session["Token"].ToString();

			var roles = await servicioApi.ObtenerAsync<List<RolModelo>>(
				"api/Roles", token);

			modelo.ListaRoles = roles.Select(r => new SelectListItem
			{
				Value = r.Id.ToString(),
				Text = r.Nombre
			}).ToList();
		}




		// POST: Usuarios/Desactivar
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<ActionResult> Desactivar(int id)
		{
			try
			{
				string token = Session["Token"].ToString();

				await servicioApi.EliminarAsync<object>(
					"api/Usuarios/" + id, token);

				TempData["Mensaje"] = "Usuario desactivado correctamente.";
			}
			catch (Exception ex)
			{
				TempData["Error"] = "No fue posible desactivar el usuario: " + ex.Message;
			}

			return RedirectToAction("Index");
		}



        // GET: Usuarios/Editar/#
        [HttpGet]
        public async Task<ActionResult> Editar(int id)
        {
            try
            {
                string token = Session["Token"].ToString();

                var usuario = await servicioApi.ObtenerAsync<UsuarioModelo>(
                    "api/Usuarios/" + id, token);

                if (usuario == null)
                {
                    return HttpNotFound();
                }

                var modelo = new UsuarioEditarModelo
                {
                    Id = usuario.Id,
                    Nombre = usuario.Nombre,
                    Email = usuario.Email,
                    IdRol = usuario.IdRol
                };

                await CargarRolesEdicion(modelo);

                return View(modelo);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "No fue posible cargar el usuario: " + ex.Message;
                return RedirectToAction("Index");
            }
        }



        // POST: Usuarios/Editar/#
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Editar(int id, UsuarioEditarModelo modelo)
        {
            if (!ModelState.IsValid)
            {
                await CargarRolesEdicion(modelo);
                return View(modelo);
            }

            try
            {
                string token = Session["Token"].ToString();

                await servicioApi.ActualizarAsync<UsuarioModelo>(
                    "api/Usuarios/" + id, modelo, token);

                TempData["Mensaje"] = "Usuario actualizado correctamente.";

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "No fue posible actualizar el usuario: " + ex.Message);

                await CargarRolesEdicion(modelo);

                return View(modelo);
            }
        }




        // Método para cargar los roles en el formulario de edición
        private async Task CargarRolesEdicion(UsuarioEditarModelo modelo)
        {
            string token = Session["Token"].ToString();

            var roles = await servicioApi.ObtenerAsync<List<RolModelo>>(
                "api/Roles", token);

            modelo.ListaRoles = roles.Select(r => new SelectListItem
            {
                Value = r.Id.ToString(),
                Text = r.Nombre
            }).ToList();
        }

    }
}
