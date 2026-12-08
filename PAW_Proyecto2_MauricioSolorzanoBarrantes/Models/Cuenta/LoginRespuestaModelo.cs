using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PAW_Proyecto2_MauricioSolorzanoBarrantes.Models.Cuenta
{
    public class LoginRespuestaModelo
    {
        public string Token { get; set; }

        public int IdUsuario { get; set; }

        public string Nombre { get; set; }

        public string Email { get; set; }

        public string Rol { get; set; }

        public DateTime Expiracion { get; set; }
    }
}