namespace alcateiasolucoesemtecnologia.WebApi.Barbearia.ViewModels.Empresas
{
    public class EstabelecimentoViewModel
    {
        public int EstabelecimentoId { get; set; }
        public string? NomeFantasia { get; set; }
        public string? RazaoSocial { get; set; }
        public string? CNPJ { get; set; }
        public string? Telefone { get; set; }
        public string? Email { get; set; }
        
        public int EmpresaId { get; set; }
        public EnderecoEstabelecimentoViewModel? EnderecoEstabelecimentos { get; set; }
    }

}
