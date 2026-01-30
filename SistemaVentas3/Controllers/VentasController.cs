using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaVentas3.Data;
using SistemaVentas3.DTOs;
using SistemaVentas3.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SistemaVentas3.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VentasController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public VentasController(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // GET: api/Ventas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<VentaResponseDTO>>> GetVentas()
        {
            var ventas = await _context.Ventas
                .Include(c => c.Detalles)
                .ThenInclude(d => d.Producto)
                .Include(c => c.Cliente)
                .ToListAsync();

            var dto = _mapper.Map<List<VentaResponseDTO>>(ventas);
            return dto;
        }

        // GET: api/Ventas/5
        [HttpGet("{id}")]
        public async Task<ActionResult<VentaResponseDTO>> GetVenta(int id)
        {
            var compra = await _context.Ventas
                .Include(c => c.Detalles)
                .ThenInclude(d => d.Producto)
                .Include(c => c.Cliente)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (compra == null) return NotFound();

            var dto = _mapper.Map<VentaResponseDTO>(compra);
            return dto;
        }

        // PUT: api/Ventas/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutVenta(int id, VentaUpdateDTO dto)
        {
            if (id != dto.Id)
                return BadRequest("El ID de la URL no coincide con el ID del DTO");

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var ventaDb = await _context.Ventas
                    .Include(c => c.Detalles)
                    .FirstOrDefaultAsync(c => c.Id == id);

                if (ventaDb == null)
                    return NotFound();

                if (!dto.Detalles.Any())
                    return BadRequest("La venta debe contener al menos un producto");

                var clienteExiste = await _context.Clientes
                    .AnyAsync(p => p.Id == dto.ClienteId);

                if (!clienteExiste)
                    return BadRequest($"El cliente {dto.ClienteId} no existe");

                foreach (var itemDb in ventaDb.Detalles)
                {
                    var producto = await _context.Productos.FindAsync(itemDb.ProductoId);
                    if (producto != null)
                        producto.Stock += itemDb.Cantidad;
                }

                _context.RemoveRange(ventaDb.Detalles);

                ventaDb.Fecha = dto.Fecha;
                ventaDb.ClienteId = dto.ClienteId;
                ventaDb.Detalles = new List<VentaDetalle>();

                foreach (var item in dto.Detalles)
                {
                    if (item.Cantidad <= 0)
                        return BadRequest("La cantidad debe ser mayor a cero");

                    if (item.Precio <= 0)
                        return BadRequest("El precio debe ser mayor a cero");

                    var producto = await _context.Productos.FindAsync(item.ProductoId);
                    if (producto == null)
                        return BadRequest($"Producto {item.ProductoId} no existe");

                    producto.Stock -= item.Cantidad;

                    ventaDb.Detalles.Add(new VentaDetalle
                    {
                        ProductoId = item.ProductoId,
                        Cantidad = item.Cantidad,
                        Precio = item.Precio
                    });
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new { mensaje = "Venta actualizada correctamente" });
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // POST: api/Ventas
        [HttpPost]
        public async Task<IActionResult> PostVenta(VentaCreateDTO dto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                if (!dto.Detalles.Any())
                    return BadRequest("La venta debe contener al menos un producto");

                var clienteExiste = await _context.Clientes
                    .AnyAsync(p => p.Id == dto.ClienteId);

                if (!clienteExiste)
                    return BadRequest($"El cliente {dto.ClienteId} no existe");

                var venta = new Venta
                {
                    ClienteId = dto.ClienteId,
                    Fecha = dto.Fecha,
                    Detalles = new List<VentaDetalle>()
                };

                foreach (var item in dto.Detalles)
                {
                    if (item.Cantidad <= 0)
                        return BadRequest("La cantidad debe ser mayor a cero");

                    if (item.Precio <= 0)
                        return BadRequest("El precio debe ser mayor a cero");

                    var producto = await _context.Productos.FindAsync(item.ProductoId);
                    if (producto == null)
                        return BadRequest($"Producto {item.ProductoId} no existe");

                    if (producto.Stock < item.Cantidad)
                        return BadRequest($"Stock insuficiente para {producto.Nombre}. Disponible: {producto.Stock}");

                    producto.Stock -= item.Cantidad;

                    venta.Detalles.Add(new VentaDetalle
                    {
                        ProductoId = item.ProductoId,
                        Cantidad = item.Cantidad,
                        Precio = item.Precio
                    });
                }

                _context.Ventas.Add(venta);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new { mensaje = "Venta registrada correctamente" });
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // DELETE: api/Ventas/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteVenta(int id)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var venta = await _context.Ventas
                    .Include(v => v.Detalles)
                    .FirstOrDefaultAsync(v => v.Id == id);

                if (venta == null)
                    return NotFound("La venta no existe");

                foreach (var detalle in venta.Detalles)
                {
                    var producto = await _context.Productos.FindAsync(detalle.ProductoId);
                    if (producto != null)
                        producto.Stock += detalle.Cantidad;
                }

                _context.Ventas.Remove(venta);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return NoContent();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

    }
}
