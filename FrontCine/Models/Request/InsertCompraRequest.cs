namespace FrontCine.Models.Request
{
    public class InsertarCompraRequest
    {
        public int IdUsuario { get; set; }
        public decimal Total { get; set; }
        public List<DetalleCompraRequest> Detalles { get; set; } = new();
    }

    public class DetalleCompraRequest
    {
        public int IdFuncion { get; set; }
        public int Cantidad { get; set; }
        public decimal Subtotal { get; set; }
    }
}
