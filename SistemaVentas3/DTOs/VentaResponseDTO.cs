namespace SistemaVentas3.DTOs
{
    public class VentaResponseDTO
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public string ClienteNombre { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
        public List<VentaDetalleResponseDTO> Detalles { get; set; } = new();
    }

}
