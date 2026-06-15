namespace fourfit.Domain.Entities
{
    public class VisitanteLinkPublico
    {
        public long Id { get; set; }
        public string Token { get; private set; } = string.Empty;
        public int EmpresaId { get; private set; }
        public Empresas? Empresa { get; set; }
        public int EstabelecimentoId { get; private set; }
        public Estabelecimentos? Estabelecimento { get; set; }
        public int ResponsavelComercialId { get; private set; }
        public Funcionarios? ResponsavelComercial { get; set; }
        public string OrigemPadrao { get; private set; } = string.Empty;
        public bool Ativo { get; private set; }
        public DateTime DataCriacao { get; private set; }
        public DateTime? DataAtualizacao { get; private set; }

        public void Registrar(
            int empresaId,
            int estabelecimentoId,
            int responsavelComercialId,
            string? origemPadrao,
            string token)
        {
            EmpresaId = empresaId;
            EstabelecimentoId = estabelecimentoId;
            ResponsavelComercialId = responsavelComercialId;
            OrigemPadrao = origemPadrao?.Trim() ?? string.Empty;
            Token = token.Trim();
            Ativo = true;
            DataCriacao = DateTime.Now;
            DataAtualizacao = null;
        }

        public void AtualizarConfiguracao(
            int responsavelComercialId,
            string? origemPadrao,
            string? novoToken = null)
        {
            ResponsavelComercialId = responsavelComercialId;
            OrigemPadrao = origemPadrao?.Trim() ?? string.Empty;

            if (!string.IsNullOrWhiteSpace(novoToken))
                Token = novoToken.Trim();

            Ativo = true;
            DataAtualizacao = DateTime.Now;
        }

        public void Desativar()
        {
            Ativo = false;
            DataAtualizacao = DateTime.Now;
        }
    }
}
