namespace FrontCine.Models.Response
{
    public class FuncionDisponibleResponse
    {
        public int IdFuncion { get; set; }
        public int IdPelicula { get; set; } // NUEVO

        public string? Titulo { get; set; }
        public string? NombreSala { get; set; }
        public DateTime FechaInicio { get; set; }
        public decimal PrecioEntrada { get; set; }
        public bool Estado { get; set; } 
    }
}
