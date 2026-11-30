
namespace API_PAW_Proyecto2_MauricioSolorzano.Models
{
    public class ProyectoUsuario
    {
        public int IdProyecto { get; set; }

        public int IdUsuario { get; set; }

        public DateTime FechaAsignacion { get; set; }

        public Proyecto? Proyecto { get; set; }

        public Usuario? Usuario { get; set; }
    }
}
