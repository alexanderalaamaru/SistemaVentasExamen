namespace SistemaVentas3.DTOs
{
    public class CompraUpdateDTO
    {
        public int Id { get; set; }
        public int ProveedorId { get; set; }
        public DateTime Fecha { get; set; }
        public List<CompraDetalleDTO> Detalles { get; set; }
    }

}
