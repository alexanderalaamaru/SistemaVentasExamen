namespace SistemaVentas3.DTOs
{
    public class VentaCreateDTO
    {
        public int ClienteId { get; set; }
        public DateTime Fecha { get; set; }
        public List<VentaDetalleDTO> Detalles { get; set; }
    }
}
