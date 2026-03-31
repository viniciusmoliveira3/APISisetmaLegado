using APISisetmaLegado.DTOs.DTOsRequest;
using APISisetmaLegado.DTOs.DTOsResponse;
using APISisetmaLegado.Entities;

namespace APISisetmaLegado.Services.Interfaces
{
    public interface IExameService
    {
        Task<List<ExameResponseDto>> AddExameAsync(List<ExameRequestDto> listExame);
        Task<List<Exame>> GetAllByIdRegistro(int id);
        Task AtualizarExames(List<ExameRequestDto> requestDtos,int idRegistro);
    }
}
