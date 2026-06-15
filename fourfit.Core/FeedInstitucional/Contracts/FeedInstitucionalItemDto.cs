namespace fourfit.Core.FeedInstitucional.Contracts
{
    public sealed class FeedInstitucionalItemDto
    {
        public long Id { get; init; }
        public int EmpresaId { get; init; }
        public int EstabelecimentoId { get; init; }
        public string EstabelecimentoNomeFantasia { get; init; } = string.Empty;
        public string Categoria { get; init; } = string.Empty;
        public string Titulo { get; init; } = string.Empty;
        public string Conteudo { get; init; } = string.Empty;
        public string AutorNome { get; init; } = string.Empty;
        public string? ImagemUrl { get; init; }
        public DateTime DataPublicacao { get; init; }
    }
}
