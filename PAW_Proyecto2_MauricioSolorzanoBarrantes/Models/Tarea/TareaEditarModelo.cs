
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace PAW_Proyecto2_MauricioSolorzanoBarrantes.Models.Tareas
{
    public class TareaEditarModelo
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El título es obligatorio.")]
        [StringLength(150, ErrorMessage = "El título no puede superar los 150 caracteres.")]
        public string Titulo { get; set; }

        [StringLength(500, ErrorMessage = "La descripción no puede superar los 500 caracteres.")]
        public string Descripcion { get; set; }

        public int? IdAsignado { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un estado.")]
        [Range(1, int.MaxValue, ErrorMessage = "Seleccione un estado válido.")]
        public int IdEstado { get; set; }

        [Required(ErrorMessage = "Debe seleccionar una prioridad.")]
        [Range(1, int.MaxValue, ErrorMessage = "Seleccione una prioridad válida.")]
        public int IdPrioridad { get; set; }

        [DataType(DataType.Date)]
        public DateTime? FechaVencimiento { get; set; }

        // Información del proyecto
        public int IdProyecto { get; set; }

        public string NombreProyecto { get; set; }

        // Listas para los campos desplegables
        public List<SelectListItem> ListaUsuarios { get; set; }

        public List<SelectListItem> ListaEstados { get; set; }

        public List<SelectListItem> ListaPrioridades { get; set; }

        public TareaEditarModelo()
        {
            ListaUsuarios = new List<SelectListItem>();
            ListaEstados = new List<SelectListItem>();
            ListaPrioridades = new List<SelectListItem>();
        }
    }
}
