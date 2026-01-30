namespace SistemaVentas3.Models
{
    public class CompraDetalle
    {
        public int Id { get; set; }
        public int CompraId { get; set; }
        public int ProductoId { get; set; }
        public int Cantidad { get; set; }
        public decimal Precio { get; set; }

        public Compra Compra { get; set; } = null!;
        public Producto Producto { get; set; } = null!;
    }
}
