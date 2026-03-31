using APISisetmaLegado.Context;
using APISisetmaLegado.Entities;
using APISisetmaLegado.Repositories.Interfaces;
using APISisetmaLegado.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace APISisetmaLegado.Repositories
{
    public class ExameRepository(AppDbContext context) : IExameRepository
    {
        public async Task AddRangExameAsync(List<Exame> request)
        {
            await context.Exame.AddRangeAsync(request);
            await context.SaveChangesAsync();
        }

        public async Task<List<Exame>> GetAllExamesAsyncByIdRegistro(int idRegistro)  =>
        
            await context.Exame
            .Where(e => e.IdRegistro == idRegistro)
            .AsNoTracking()
            .ToListAsync();

        public async Task UpdateRange(List<Exame> request)
        {
            context.UpdateRange(request);
            await context.SaveChangesAsync();   
        }
    }
}
