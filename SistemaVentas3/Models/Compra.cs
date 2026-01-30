namespace SistemaVentas3.Models
{
    public class Compra
    {
        public int Id { get; set; }
        public int ProveedorId { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Now;
        public decimal Total { get; set; }

        public Proveedor Proveedor { get; set; } = null!;
        public List<CompraDetalle> Detalles { get; set; } = new();
    }
}
