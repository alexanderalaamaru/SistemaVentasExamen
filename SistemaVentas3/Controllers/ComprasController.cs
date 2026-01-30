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
    public class ComprasController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public ComprasController(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // GET: api/Compras
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CompraResponseDTO>>> GetCompras()
        {
            var compras = await _context.Compras
                .Include(c => c.Detalles)
                .ThenInclude(d => d.Producto)
                .Include(c => c.Proveedor)
                .ToListAsync();

            var dto = _mapper.Map<List<CompraResponseDTO>>(compras);
            return dto;
        }


        // GET: api/Compras/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CompraResponseDTO>> GetCompra(int id)
        {
            var compra = await _context.Compras
                .Include(c => c.Detalles)
                .ThenInclude(d => d.Producto)
                .Include(c => c.Proveedor)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (compra == null) return NotFound();

            var dto = _mapper.Map<CompraResponseDTO>(compra);
            return dto;
        }


        // PUT: api/Compras/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCompra(int id, CompraUpdateDTO dto)
        {
            if (id != dto.Id)
                return BadRequest("El ID de la URL no coincide con el ID del DTO");

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var compraDb = await _context.Compras
                    .Include(c => c.Detalles)
                    .FirstOrDefaultAsync(c => c.Id == id);

                if (compraDb == null)
                    return NotFound();

                // Validaciones básicas
                if (!dto.Detalles.Any())
                    return BadRequest("La compra debe contener al menos un producto");

                var proveedorExiste = await _context.Proveedores
                    .AnyAsync(p => p.Id == dto.ProveedorId);

                if (!proveedorExiste)
                    return BadRequest($"El proveedor {dto.ProveedorId} no existe");

                // Revertir stock anterior
                foreach (var itemDb in compraDb.Detalles)
                {
                    var producto = await _context.Productos.FindAsync(itemDb.ProductoId);
                    if (producto != null)
                        producto.Stock -= itemDb.Cantidad;
                }

                // Limpiar detalles anteriores
                _context.RemoveRange(compraDb.Detalles);

                // Actualizar compra
                compraDb.Fecha = dto.Fecha;
                compraDb.ProveedorId = dto.ProveedorId;
                compraDb.Detalles = new List<CompraDetalle>();

                foreach (var item in dto.Detalles)
                {
                    if (item.Cantidad <= 0)
                        return BadRequest("La cantidad debe ser mayor a cero");

                    if (item.Precio <= 0)
                        return BadRequest("El precio debe ser mayor a cero");

                    var producto = await _context.Productos.FindAsync(item.ProductoId);
                    if (producto == null)
                        return BadRequest($"Producto {item.ProductoId} no existe");

                    // Sumar stock nuevo
                    producto.Stock += item.Cantidad;

                    compraDb.Detalles.Add(new CompraDetalle
                    {
                        ProductoId = item.ProductoId,
                        Cantidad = item.Cantidad,
                        Precio = item.Precio
                    });
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new { mensaje = "Compra actualizada correctamente" });
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }


        // POST: api/Compras
        [HttpPost]
        public async Task<IActionResult> PostCompra(CompraCreateDTO dto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                if (!dto.Detalles.Any())
                    return BadRequest("La compra debe contener al menos un producto");

                var proveedorExiste = await _context.Proveedores
                    .AnyAsync(p => p.Id == dto.ProveedorId);

                if (!proveedorExiste)
                    return BadRequest($"El proveedor {dto.ProveedorId} no existe");

                var compra = new Compra
                {
                    ProveedorId = dto.ProveedorId,
                    Fecha = dto.Fecha,
                    Detalles = new List<CompraDetalle>()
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

                    producto.Stock += item.Cantidad;

                    compra.Detalles.Add(new CompraDetalle
                    {
                        ProductoId = item.ProductoId,
                        Cantidad = item.Cantidad,
                        Precio = item.Precio
                    });
                }

                _context.Compras.Add(compra);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new { mensaje = "Compra registrada correctamente" });
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // DELETE: api/Compras/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCompra(int id)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var compra = await _context.Compras
                    .Include(c => c.Detalles)
                    .FirstOrDefaultAsync(c => c.Id == id);

                if (compra == null)
                    return NotFound("La compra no existe");

                foreach (var detalle in compra.Detalles)
                {
                    var producto = await _context.Productos.FindAsync(detalle.ProductoId);
                    if (producto != null)
                        producto.Stock -= detalle.Cantidad;
                }

                _context.Compras.Remove(compra);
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
