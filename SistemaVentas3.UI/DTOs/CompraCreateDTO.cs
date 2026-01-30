namespace SistemaVentas3.DTOs
{
    public class CompraCreateDTO
    {
        public int ProveedorId { get; set; }
        public DateTime Fecha { get; set; }
        public List<CompraDetalleDTO> Detalles { get; set; }
    }
}
