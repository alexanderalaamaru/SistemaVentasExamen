namespace SistemaVentas3.DTOs
{
    public class CompraDetalleCreateDTO
    {
        public int ProductoId { get; set; }
        public string Nombre { get; set; } // solo para mostrar en UI
        public int Cantidad { get; set; }
        public decimal Precio { get; set; }
    }
}
