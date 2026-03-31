using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace APISisetmaLegado.DTOs.DTOsRequest
{
    public class RegistroRequestDto
    {
        public int Id { get; set; } 
        public int IdPaciente { get; set; }
        public int IdProfissionalSaudeExecutor { get; set; }
        public int IdProfissionalSaudeSolicitante { get; set; }
        public int IdLocalEntrega { get; set; }

        public DateTime? DataColeta { get; set; }
        public bool Urgente { get; set; }

        public string? Observacao { get; set; }
        public string? EmailPaciente { get; set; }
        public bool Ativo {  get; set; }

        public List<ExameRequestDto> Exames { get; set; }
    }
}
