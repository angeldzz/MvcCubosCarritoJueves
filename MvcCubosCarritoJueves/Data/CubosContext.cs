using Microsoft.EntityFrameworkCore;
using MvcCubosCarritoJueves.Models;

namespace MvcCubosCarritoJueves.Data
{
    public class CubosContext: DbContext
    {
        public CubosContext(DbContextOptions<CubosContext> options) : base(options)
        { }
        public DbSet<Cubos> Cubos { get; set; }
        public DbSet<Compra> Compra { get; set; }
    }
}
