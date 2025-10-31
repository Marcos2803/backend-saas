namespace alcateiasolucoesemtecnologia.Domain.Entities
{
    public class Empresas
    {
        public int EmpresaId { get; set; }
        public string? RazaoSocial { get;set; }
        public string? ProprietarioNome { get; set; }
        public string? CNPJ { get; set; }
        public string? Telefone { get; set; }
        public string? Email { get; set; }
        public string? DataCriacao { get; set; }
        public bool? Ativo { get; set; }
    }
}
