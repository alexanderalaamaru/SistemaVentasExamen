namespace SistemaVentas3.Models
{
    public class Venta
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Now;
        public decimal Total { get; set; }

        public Cliente Cliente { get; set; } = null!;
        public List<VentaDetalle> Detalles { get; set; } = new();
    }
}
