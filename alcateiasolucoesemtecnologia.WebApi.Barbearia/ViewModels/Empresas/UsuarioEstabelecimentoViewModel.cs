namespace alcateiasolucoesemtecnologia.WebApi.Barbearia.ViewModels.Empresas
{
    public class UsuarioEstabelecimentoViewModel
    {
        public string? UsuarioId { get; set; }
        public int EstabelecimentoId { get; set; }
        public int CargoId { get; set; }
        public DateTime? DataCadastro { get; set; }
        public DateTime? DataAt { get; set; }
        public bool Ativo { get; set; }
    }
}
