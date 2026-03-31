
using APISisetmaLegado.Entities;

namespace APISisetmaLegado.Repositories.Interfaces
{
    public interface IExameRepository
    {
        Task AddRangExameAsync(List<Exame> request);
        Task<List<Exame>> GetAllExamesAsyncByIdRegistro(int idRegistro);
        Task UpdateRange(List<Exame> request);

    }
}
