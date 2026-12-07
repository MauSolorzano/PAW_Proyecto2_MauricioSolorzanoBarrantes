
using System;

namespace PAW_Proyecto2_MauricioSolorzanoBarrantes.Models.Usuarios
{
    public class UsuarioModelo
    {
        public int Id { get; set; }

        public string Nombre { get; set; }

        public string Email { get; set; }

        public int IdRol { get; set; }
        public string Rol { get; set; }

        public DateTime FechaRegistro { get; set; }

        public bool Activo { get; set; }
    }
}
