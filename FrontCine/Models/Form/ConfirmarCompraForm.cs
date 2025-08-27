namespace FrontCine.Models.Form
{
    public class ConfirmarCompraForm
    {
        public int IdFuncion { get; set; }
        public string? Titulo { get; set; }
        public string? NombreSala { get; set; }
        public DateTime FechaInicio { get; set; }
        public decimal PrecioEntrada { get; set; }

        public int Cantidad { get; set; }
        public decimal Subtotal => PrecioEntrada * Cantidad;
    }
}
