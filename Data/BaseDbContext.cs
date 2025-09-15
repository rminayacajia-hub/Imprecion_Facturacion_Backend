using Imprecion_Facturacion_Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Imprecion_Facturacion_Backend.Data
{
    public class BaseDbContext: DbContext

    {
        public BaseDbContext(DbContextOptions op) : base(op)
        {
        }

        public DbSet<Clientes> Clientes { get; set; }
        public DbSet<Productos> Productos { get; set; }
        public DbSet<DetalleFacturas> DetalleFacturas { get; set; }
        public DbSet<Facturas> Facturas { get; set; }
    }
}
