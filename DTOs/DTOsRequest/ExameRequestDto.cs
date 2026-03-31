namespace APISisetmaLegado.DTOs.DTOsRequest
{
    public class ExameRequestDto
    {
        public int Id { get; set; } 
        public int IdRegistro {  get; set; }
        public int IdTipoExame { get; set; }
        public string? CodigoMaterial { get; set; }
        public bool Status {  get; set; }
    }
}
