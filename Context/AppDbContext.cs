using APISisetmaLegado.Entities;
using Microsoft.EntityFrameworkCore;

namespace APISisetmaLegado.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            
        }

 
        public DbSet<Registro> Registros { get; set; }
        public DbSet<Exame> Exame { get; set; }
    }
}
