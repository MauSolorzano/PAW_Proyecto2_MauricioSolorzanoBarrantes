
using PAW_Proyecto2_MauricioSolorzanoBarrantes.Models.Usuarios;
using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace PAW_Proyecto2_MauricioSolorzanoBarrantes.Models.Proyectos
{
    public class ProyectoFormularioModelo
    {
        [Required(ErrorMessage = "El nombre del proyecto es obligatorio.")]
        public string Nombre { get; set; }

        public string Descripcion { get; set; }

        [Required(ErrorMessage = "La fecha de inicio es obligatoria.")]
        [DataType(DataType.Date)]
        public DateTime FechaInicio { get; set; }

        [DataType(DataType.Date)]
        public DateTime? FechaFinEstimada { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un responsable.")]
        [Range(1, int.MaxValue, ErrorMessage = "Seleccione un responsable válido.")]
        public int IdResponsable { get; set; }

        // Usuarios que se asignarán al proyecto
        public List<int> IdsUsuariosAsignados { get; set; } = new List<int>();

        // Usuarios disponibles para seleccionar
        public List<UsuarioModelo> UsuariosDisponibles { get; set; }

        public IEnumerable<SelectListItem> ListaUsuarios
        {
            get
            {
                if (UsuariosDisponibles == null)
                {
                    return new List<SelectListItem>();
                }

                return UsuariosDisponibles
                    .Where(u => u.Activo)
                    .Select(u => new SelectListItem
                    {
                        Value = u.Id.ToString(),
                        Text = u.Nombre
                    });
            }
        }
    }
}
