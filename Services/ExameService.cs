using APISisetmaLegado.DTOs.DTOsRequest;
using APISisetmaLegado.DTOs.DTOsResponse;
using APISisetmaLegado.Entities;
using APISisetmaLegado.Repositories.Interfaces;
using APISisetmaLegado.Services.Interfaces;

namespace APISisetmaLegado.Services
{
    public class ExameService(IExameRepository exameRepository) : IExameService
    {
        public async Task<List<ExameResponseDto>> AddExameAsync(List<ExameRequestDto> listExame)
        {
            if (!listExame.Any())
                throw new ArgumentNullException(nameof(listExame));


            List<Exame> list = listExame.Select(x => new Exame
            {
                IdRegistro = x.IdRegistro,
                CodigoMaterial = x.CodigoMaterial,
                IdTipoExame = x.IdTipoExame,
                Status = true
            }).ToList();

            await exameRepository.AddRangExameAsync(list);

            return  list.Select(x => new ExameResponseDto
            {
                IdExame = x.Id,
                IdTipoExame = x.IdTipoExame,
                Status = x.Status
            }).ToList();    

        }

        public async Task<List<Exame>> GetAllByIdRegistro(int id)
        {
           return await exameRepository.GetAllExamesAsyncByIdRegistro(id);
        }
        public async Task AtualizarExames(List<ExameRequestDto> requestDtos, int idRegistro) 
        {
            var listEntites = await GetAllByIdRegistro(idRegistro);
            var listExamesAdd = new List<Exame>();
            var listExamesUpdate = new List<Exame>();
            foreach (var exameDto in requestDtos)
            {
                var exameExistente = listEntites
                    .FirstOrDefault(x => x.Id == exameDto.Id);

                if (exameExistente != null)
                {
                    exameExistente.IdTipoExame = exameDto.Id;
                    exameExistente.CodigoMaterial = exameDto.CodigoMaterial;
                    exameExistente.DataAtualizacao = DateTime.Now;

                    listExamesUpdate.Add(exameExistente);
                }
                else
                {
                    var novoExame = new Exame
                    {
                         IdRegistro= exameDto.IdRegistro,
                        Status = exameDto.Status,
                        CodigoMaterial = exameDto.CodigoMaterial,
                        DataCadastro = DateTime.Now
                    };
                    listExamesAdd.Add(novoExame);
                }
            }
            await exameRepository.AddRangExameAsync(listExamesAdd);
            await exameRepository.UpdateRange(listExamesUpdate);
        }
    }
}
