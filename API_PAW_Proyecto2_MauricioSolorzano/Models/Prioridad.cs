namespace API_PAW_Proyecto2_MauricioSolorzano.Models
{
    public class Prioridad
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public ICollection<Tarea> Tareas { get; set; } = new List<Tarea>();
    }
}
