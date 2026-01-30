namespace SistemaVentas3.Models
{
    public class Proveedor
    {
        public int Id { get; set; }

        // Información básica
        public string Nombre { get; set; } = null!;
        public string RazonSocial { get; set; } = null!;
        public string NIT { get; set; } = null!;

        // Contacto
        public string Email { get; set; } = null!;
        public string Telefono { get; set; } = null!;
        public string Direccion { get; set; } = null!;

        // Datos adicionales
        public DateTime FechaRegistro { get; set; } = DateTime.Now;
        public bool Activo { get; set; } = true;
    }
}
