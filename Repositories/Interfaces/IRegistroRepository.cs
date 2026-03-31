using APISisetmaLegado.Entities;

namespace APISisetmaLegado.Repositories.Interfaces
{
    public interface IRegistroRepository
    {
        Task AddAsync(Registro registro);
        Task UpdateAsync(Registro registro);
        Task<Registro> GetRegistroAsync(int id);
    }
}
