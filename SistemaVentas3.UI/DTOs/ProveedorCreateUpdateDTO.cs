namespace SistemaVentas3.DTOs
{
    public class ProveedorCreateUpdateDTO
    {
        public string Nombre { get; set; } = null!;
        public string RazonSocial { get; set; } = null!;
        public string NIT { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Telefono { get; set; } = null!;
        public string Direccion { get; set; } = null!;
        public bool Activo { get; set; } = true;
    }
}
