namespace APISisetmaLegado.DTOs.DTOsResponse
{
    public class RegistroResponseDto
    {
        public int IdRegistro { get; set; }
        public int Codigo { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime PrevisaoEntrega { get; set; }
        
        public int IdPaciente { get; set; }
        public int IdProfissionalExecutor { get; set; }
        public int IdProfissinalSolicitante { get; set; }
        public int IdLocalEntrega { get; set; }

        public PacienteResponseDto Paciente { get; set; }
        public ProfissionalSaudeResponseDto ProfissionalExecutor { get; set; }
        public ProfissionalSaudeResponseDto? ProfissionalSolicitante { get; set; }

        public List<ExameResponseDto> Exames { get; set; }
        public LocalEntregaResponseDto LocalEntrega { get; set; }
    }
}
