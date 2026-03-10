using Microsoft.EntityFrameworkCore;
using ZapasPractica.Models;

namespace ZapasPractica.Data
{
    public class ZapatilasPracticaContext: DbContext
    {
        public ZapatilasPracticaContext(DbContextOptions<ZapatilasPracticaContext> options) : base(options) { }

        public DbSet<Zapatilla> Zapatillas { get; set; }
        public DbSet<ImagenZapatilla> ImagenZapatillas { get; set; }

    }
}
