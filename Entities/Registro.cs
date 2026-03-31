using System.Xml.Linq;

namespace APISisetmaLegado.Entities
{
    public class Registro
    {
        public int Id { get; set; }
        public int Codigo { get; set; }

        public int IdPaciente { get; set; }
        public int IdProfissionalSaudeExecutor { get; set; }
        public int IdProfissionalSaudeSolicitante { get; set; }
        public int IdLocalEntrega { get; set; }    

        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public DateTime? DataColeta { get; set; }
        public DateTime PrevisaoEntrega { get; set; }

        public bool Urgente { get; set; }
        public string? Observacao { get; set; }
        public string? EmailPaciente { get; set; }
        public int IdUsuario { get; set; }
        public int? IdUsuarioModificador { get; set; }

        public bool Ativo { get; set; }

        public virtual Paciente Paciente { get; set; }
        public virtual ProfissionalSaude ProfissionalSaudeExecutor { get; set; }
        public virtual ProfissionalSaude ProfissionalSaudeSolicitante { get; set; }
        public virtual LocalEntrega LocalEntrega { get; set; }

        public virtual ICollection<Exame> Exames { get; set; } = new List<Exame>();


    }
}
