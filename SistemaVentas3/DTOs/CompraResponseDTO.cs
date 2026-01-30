namespace SistemaVentas3.DTOs
{
    public class CompraResponseDTO
    {
        public int Id { get; set; }
        public int ProveedorId { get; set; }
        public string ProveedorNombre { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
        public List<CompraDetalleResponseDTO> Detalles { get; set; } = new();
    }

}
