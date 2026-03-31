using APISisetmaLegado.DTOs.DTOsRequest;
using APISisetmaLegado.DTOs.DTOsResponse;
using APISisetmaLegado.Entities;
using APISisetmaLegado.Repositories.Interfaces;
using APISisetmaLegado.Services.Interfaces;
using Microsoft.Win32;

namespace APISisetmaLegado.Services
{
    public class RegistroService(IRegistroRepository registroRepository, IExameService exameService) : IRegistroService
    {
        public async Task<RegistroResponseDto> AdicionarRegistroAsync(RegistroRequestDto requestDto, int idUsuario)
        {
            var listExamesRequest = requestDto.Exames.ToList();

            Registro registro = new Registro
            {
                IdPaciente = requestDto.IdPaciente,
                IdProfissionalSaudeExecutor = requestDto.IdProfissionalSaudeExecutor,
                IdProfissionalSaudeSolicitante = requestDto.IdProfissionalSaudeSolicitante,
                DataCadastro = DateTime.Now,
                DataAtualizacao = null,
                DataColeta = requestDto.DataColeta,
                PrevisaoEntrega = DateTime.Now.AddDays(5),
                Urgente = requestDto.Urgente,
                Observacao = requestDto.Observacao,
                EmailPaciente = requestDto.EmailPaciente,
                IdUsuario = idUsuario,
                IdUsuarioModificador = null,
                IdLocalEntrega = requestDto.IdLocalEntrega,
                Ativo = true
            };

            await registroRepository.AddAsync(registro);

            listExamesRequest.ForEach(x => x.IdRegistro = registro.Id);

            var listExameReponse = await exameService.AddExameAsync(listExamesRequest);

            ExameResponseDto exame = new ExameResponseDto
             {
                IdTipoExame = 2,
                Status = true,
                IdExame = 333
            };


            return new RegistroResponseDto
            {
                IdRegistro = registro.Id,
                Codigo = registro.Codigo,
                DataCadastro = registro.DataCadastro,
                PrevisaoEntrega = registro.PrevisaoEntrega,
                Exames = listExameReponse,
                IdPaciente = registro.IdPaciente,
                IdLocalEntrega = registro.IdLocalEntrega,
                IdProfissinalSolicitante = registro.IdProfissionalSaudeSolicitante,
                IdProfissionalExecutor = registro.IdProfissionalSaudeExecutor
            };

        }

        public async Task<RegistroResponseDto> AlterarRegistroAsync(RegistroRequestDto requestDto, int idUsuario)
        {
            var listExamesRequest = requestDto.Exames.ToList();

            var entite = await  registroRepository.GetRegistroAsync(requestDto.Id);

            if (entite == null)
                throw new Exception("Registro não encontrado");

            entite.IdPaciente = requestDto.IdPaciente;
            entite.IdProfissionalSaudeExecutor = requestDto.IdProfissionalSaudeExecutor;
            entite.IdProfissionalSaudeSolicitante = requestDto.IdProfissionalSaudeSolicitante;
            entite.DataAtualizacao = DateTime.Now;
            entite.Urgente = requestDto.Urgente;
            entite.EmailPaciente = requestDto.EmailPaciente;
            entite.Ativo = requestDto.Ativo;
            entite.Observacao = requestDto.Observacao;


            await registroRepository.UpdateAsync(entite);
            await exameService.AtualizarExames(listExamesRequest, requestDto.Id);


            var listExames = await exameService.GetAllByIdRegistro(requestDto.Id);

            var listExamesResponse = listExames.Select(x => new ExameResponseDto
            {
                IdExame = x.Id,
                IdTipoExame = x.IdTipoExame,
                Status = x.Status,
            }).ToList();
                

            return new RegistroResponseDto
            {
                IdRegistro = entite.Id,
                Codigo = entite.Codigo,
                DataCadastro = entite.DataCadastro,
                PrevisaoEntrega = entite.PrevisaoEntrega,
                Exames = listExamesResponse,
                IdPaciente = entite.IdPaciente,
                IdLocalEntrega = entite.IdLocalEntrega,
                IdProfissinalSolicitante = entite.IdProfissionalSaudeSolicitante,
                IdProfissionalExecutor = entite.IdProfissionalSaudeExecutor
            };
        }

        public async Task<RegistroResponseDto> GetById(int idRegistro)
        {
            if (idRegistro == 0)
                throw new ArgumentException("Erro ao buscar");

            var registro = await registroRepository.GetRegistroAsync(idRegistro);


            var listExamesResponse = registro.Exames.Select(x => new ExameResponseDto
            {
                IdExame = x.Id,
                IdTipoExame = x.IdTipoExame,
                Status = x.Status,
            }).ToList();

            return new RegistroResponseDto
            {
                IdRegistro = registro.Id,
                Codigo = registro.Codigo,
                DataCadastro = registro.DataCadastro,
                PrevisaoEntrega = registro.PrevisaoEntrega,
                Exames = listExamesResponse,
                IdPaciente = registro.IdPaciente,
                IdLocalEntrega = registro.IdLocalEntrega,
                IdProfissinalSolicitante = registro.IdProfissionalSaudeSolicitante,
                IdProfissionalExecutor = registro.IdProfissionalSaudeExecutor
            };
        }
    }
}
