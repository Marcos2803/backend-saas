namespace fourfit.Domain.Entities
{
    public class FeedInstitucionalItem
    {
        public long Id { get; set; }
        public int EmpresaId { get; set; }
        public int EstabelecimentoId { get; set; }
        public Estabelecimentos? Estabelecimento { get; set; }
        public string Categoria { get; set; } = string.Empty;
        public string Titulo { get; set; } = string.Empty;
        public string Conteudo { get; set; } = string.Empty;
        public string AutorNome { get; set; } = string.Empty;
        public string? ImagemUrl { get; set; }
        public DateTime DataPublicacao { get; set; }
        public bool Ativo { get; set; }

        public void AtualizarDados(
            int empresaId,
            int estabelecimentoId,
            string categoria,
            string titulo,
            string conteudo,
            string autorNome,
            string? imagemUrl,
            DateTime dataPublicacao,
            bool ativo)
        {
            EmpresaId = empresaId;
            EstabelecimentoId = estabelecimentoId;
            Categoria = categoria.Trim();
            Titulo = titulo.Trim();
            Conteudo = conteudo.Trim();
            AutorNome = autorNome.Trim();
            ImagemUrl = string.IsNullOrWhiteSpace(imagemUrl) ? null : imagemUrl.Trim();
            DataPublicacao = dataPublicacao;
            Ativo = ativo;
        }

        public void Inativar()
        {
            Ativo = false;
        }
    }
}
