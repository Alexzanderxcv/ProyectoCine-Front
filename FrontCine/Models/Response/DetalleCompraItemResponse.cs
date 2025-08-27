namespace FrontCine.Models.Response
{
    public class DetalleCompraItemResponse
    {
        public int IdDetalle { get; set; }
        public string? Titulo { get; set; }
        public string? NombreSala { get; set; }
        public DateTime FechaInicio { get; set; }
        public int Cantidad { get; set; }
        public decimal Subtotal { get; set; }
    }
}
