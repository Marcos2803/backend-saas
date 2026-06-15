namespace fourfit.WebApi.Academia.ViewModels.Visitantes
{
    public sealed class CadastrarVisitanteViewModel
    {
        public string? Nome { get; set; }
        public string? Telefone { get; set; }
        public string? Email { get; set; }
        public string? Documento { get; set; }
        public string? Origem { get; set; }
        public int ResponsavelComercialId { get; set; }
        public string? Observacao { get; set; }
    }

    public sealed class ValidarDuplicidadeVisitanteViewModel
    {
        public string? Telefone { get; set; }
        public string? Email { get; set; }
        public string? Documento { get; set; }
        public long? IgnoreVisitanteId { get; set; }
    }

    public sealed class AtualizarVisitanteStatusViewModel
    {
        public string? Status { get; set; }
        public string? Observacao { get; set; }
    }

    public sealed class ConfigurarLinkPublicoVisitanteViewModel
    {
        public string? OrigemPadrao { get; set; }
        public int ResponsavelComercialId { get; set; }
        public bool RegenerarToken { get; set; }
    }

    public sealed class CadastrarVisitantePublicoViewModel
    {
        public string? Nome { get; set; }
        public string? Telefone { get; set; }
        public string? Email { get; set; }
        public string? Observacao { get; set; }
    }
}
