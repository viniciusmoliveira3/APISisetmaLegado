namespace APISisetmaLegado.Entities
{
    public class Exame
    {
        public int Id { get; set; }

        public int IdRegistro { get; set; }  
        public int IdTipoExame { get; set; }

        public string? CodigoMaterial { get; set; }

        public DateTime? DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual Registro Registro { get; set; }
        public bool Status { get; set; }    
    }
}
