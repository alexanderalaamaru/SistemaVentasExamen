namespace SistemaVentas3.DTOs
{
    public class ClienteCreateUpdateDTO
    {
        public string Nombre { get; set; } = null!;
        public string Apellido { get; set; } = null!;
        public string DocumentoIdentidad { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Telefono { get; set; } = null!;
        public string Direccion { get; set; } = null!;
        public bool Activo { get; set; } = true; // valor por defecto
    }
}
