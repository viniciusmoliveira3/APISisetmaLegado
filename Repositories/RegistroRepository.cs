using APISisetmaLegado.Context;
using APISisetmaLegado.Entities;
using APISisetmaLegado.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace APISisetmaLegado.Repositories
{
    public class RegistroRepository(AppDbContext appContext) : IRegistroRepository
    {

        public async Task AddAsync(Registro registro)
        {
            await appContext.Registros.AddAsync(registro);
            await appContext.SaveChangesAsync();
        }

        public async Task<Registro> GetRegistroAsync(int id) => 
        
            await appContext.Registros.
                 Include(x => x.Exames)
                 .AsNoTracking()
                 .FirstOrDefaultAsync();
        

        public async Task UpdateAsync(Registro registro)
        {
            appContext.Update(registro);
            await appContext.SaveChangesAsync();

        }
    }
}
