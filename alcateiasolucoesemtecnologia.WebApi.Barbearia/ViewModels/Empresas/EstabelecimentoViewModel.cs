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
        public DateTime? DataCriacao { get; set; } = DateTime.Now;
        public DateTime? DataAt { get; set; }
        public bool Ativo { get; set; }
        public int EmpresaId { get; set; }
    }
}
