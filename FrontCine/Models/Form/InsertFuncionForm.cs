namespace FrontCine.Models.Form
{
    public class InsertFuncionForm
    {
        public int IdPelicula { get; set; }

        public int IdSala { get; set; }

        public DateTime FechaInicio { get; set; }

        public decimal PrecioEntrada { get; set; }

        public bool Estado { get; set; }
    }
}
