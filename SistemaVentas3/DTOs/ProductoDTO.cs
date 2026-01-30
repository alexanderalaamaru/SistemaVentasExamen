namespace SistemaVentas3.DTOs
{
    public class ProductoDTO
    {
        public int Id { get; set; }          
        public string Nombre { get; set; } = null!;
        public decimal Precio { get; set; }
        public int Stock { get; set; }
    }

}
