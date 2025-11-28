namespace alcateiasolucoesemtecnologia.WebApi.Barbearia.ViewModels.Empresas
{
    public class EmpresaViewModel
    {
        public int EmpresaId { get; set; }
        public string? RazaoSocial { get; set; }
        public string? ProprietarioNome { get; set; }
        public string? CNPJ { get; set; }
        public string? Telefone { get; set; }
        public string? Email { get; set; }
        public DateTime? DataCriacao { get; set; } = DateTime.Now;
        public DateTime? DataAt { get; set; }
        public bool? Ativo { get; set; }
        public byte[]? Logo { get; set; }
        public string? UserId { get; set; }
        public EstabelecimentoViewModel? Estabelecimento { get; set; }
        public EnderecoEstabelecimentoViewModel? EnderecoEstabelecimento{ get; set; }


    }
}
