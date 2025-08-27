namespace FrontCine.Models.Response
{
    public class CompraDetalleResponse
    {
        public int IdCompra { get; set; }
        public string? Usuario { get; set; }
        public DateTime FechaCompra { get; set; }
        public decimal Total { get; set; }

        public List<DetalleCompraItemResponse> Detalles { get; set; } = new();
    }
}
