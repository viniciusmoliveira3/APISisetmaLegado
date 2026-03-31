using APISisetmaLegado.Entities;
using Microsoft.EntityFrameworkCore;

namespace APISisetmaLegado.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options ) : base( options ) 
        {

        }

        DbSet<Registro> Registro { get;set; }
        DbSet<LocalEntrega> LocalEntrega { get;set; }
        DbSet<Paciente> Paciente { get;set; }
        DbSet<ProfissionalSaude> ProfissionalSaude { get;set; }
        DbSet<Exame> Exame { get;set; }
        DbSet<Usuario> Usuarios{ get;set; }

    }
}
