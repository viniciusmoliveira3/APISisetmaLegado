using APISisetmaLegado.DTOs.DTOsRequest;
using APISisetmaLegado.DTOs.DTOsResponse;

namespace APISisetmaLegado.Services.Interfaces
{
    public interface IRegistroService
    {
        Task<RegistroResponseDto> AdicionarRegistroAsync(RegistroRequestDto requestDto, int idUsuario);
        Task<RegistroResponseDto> AlterarRegistroAsync(RegistroRequestDto requestDto, int idUsuario);
        Task<RegistroResponseDto> GetById(int idRegistro);

    }
}
