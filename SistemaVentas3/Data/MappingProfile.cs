using AutoMapper;
using SistemaVentas3.DTOs;
using SistemaVentas3.Models;

namespace SistemaVentas3.Data
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Mapear Producto ↔ ProductoDTO
            CreateMap<Producto, ProductoDTO>().ReverseMap();




            //// Mapear Cliente ↔ ClienteDTO
            //CreateMap<Cliente, ClienteDTO>().ReverseMap();

            //// Mapear Proveedor ↔ ProveedorDTO
            //CreateMap<Proveedor, ProveedorDTO>().ReverseMap();

            // Cliente
            CreateMap<Cliente, ClienteDTO>();
            CreateMap<ClienteCreateUpdateDTO, Cliente>();

            // Proveedor
            CreateMap<Proveedor, ProveedorDTO>();
            CreateMap<ProveedorCreateUpdateDTO, Proveedor>();




            // Mapear Compra ↔ CompraDTO
            CreateMap<Compra, CompraCreateDTO>().ReverseMap();

            // Mapear CompraDetalle ↔ CompraDetalleDTO
            CreateMap<CompraDetalle, CompraDetalleDTO>().ReverseMap();

            // Mapear Venta ↔ VentaDTO
            CreateMap<Venta, VentaDTO>().ReverseMap();

            // Mapear VentaDetalle ↔ VentaDetalleDTO
            CreateMap<VentaDetalle, VentaDetalleDTO>().ReverseMap();

            // Compra → CompraResponseDTO
            CreateMap<Compra, CompraResponseDTO>()
                .ForMember(dest => dest.ProveedorNombre, opt => opt.MapFrom(src => src.Proveedor.Nombre));

            // CompraDetalle → CompraDetalleResponseDTO
            CreateMap<CompraDetalle, CompraDetalleResponseDTO>()
                .ForMember(dest => dest.ProductoNombre, opt => opt.MapFrom(src => src.Producto.Nombre));

            // Venta → VentaResponseDTO
            CreateMap<Venta, VentaResponseDTO>()
                .ForMember(dest => dest.ClienteNombre, opt => opt.MapFrom(src => src.Cliente.Nombre));

            // VentaDetalle → VentaDetalleResponseDTO
            CreateMap<VentaDetalle, VentaDetalleResponseDTO>()
                .ForMember(dest => dest.ProductoNombre, opt => opt.MapFrom(src => src.Producto.Nombre));
        }
    }
}
