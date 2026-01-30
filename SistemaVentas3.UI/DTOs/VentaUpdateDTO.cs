namespace SistemaVentas3.DTOs
{
    public class VentaUpdateDTO
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public DateTime Fecha { get; set; }
        public List<VentaDetalleDTO> Detalles { get; set; }
    }

}
