namespace SistemaVentas3.Models
{
    public class VentaDetalle
    {
        public int Id { get; set; }
        public int VentaId { get; set; }
        public int ProductoId { get; set; }
        public int Cantidad { get; set; }
        public decimal Precio { get; set; }

        public Venta Venta { get; set; } = null!;
        public Producto Producto { get; set; } = null!;
    }
}
