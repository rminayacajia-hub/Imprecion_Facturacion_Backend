using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Imprecion_Facturacion_Backend.Data;
using Imprecion_Facturacion_Backend.Models;

namespace Imprecion_Facturacion_Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DetalleFactura : ControllerBase
    {
        private readonly BaseDbContext _context;

        public DetalleFactura(BaseDbContext context)
        {
            _context = context;
        }

        // GET: api/DetalleFactura
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DetalleFacturas>>> GetDetalleFacturas()
        {
            return await _context.DetalleFacturas.ToListAsync();
        }

        // GET: api/DetalleFactura/5
        [HttpGet("{id}")]
        public async Task<ActionResult<DetalleFacturas>> GetDetalleFacturas(int id)
        {
            var detalleFacturas = await _context.DetalleFacturas.FindAsync(id);

            if (detalleFacturas == null)
            {
                return NotFound();
            }

            return detalleFacturas;
        }

        // PUT: api/DetalleFactura/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutDetalleFacturas(int id, DetalleFacturas detalleFacturas)
        {
            if (id != detalleFacturas.Id)
            {
                return BadRequest();
            }

            _context.Entry(detalleFacturas).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DetalleFacturasExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/DetalleFactura
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<DetalleFacturas>> PostDetalleFacturas(DetalleFacturas detalleFacturas)
        {
            _context.DetalleFacturas.Add(detalleFacturas);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetDetalleFacturas", new { id = detalleFacturas.Id }, detalleFacturas);
        }

        // DELETE: api/DetalleFactura/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDetalleFacturas(int id)
        {
            var detalleFacturas = await _context.DetalleFacturas.FindAsync(id);
            if (detalleFacturas == null)
            {
                return NotFound();
            }

            _context.DetalleFacturas.Remove(detalleFacturas);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool DetalleFacturasExists(int id)
        {
            return _context.DetalleFacturas.Any(e => e.Id == id);
        }
    }
}
