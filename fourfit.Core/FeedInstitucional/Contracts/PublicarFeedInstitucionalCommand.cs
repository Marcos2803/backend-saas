namespace fourfit.Core.FeedInstitucional.Contracts
{
    public sealed class PublicarFeedInstitucionalCommand
    {
        public string Categoria { get; init; } = string.Empty;
        public string Titulo { get; init; } = string.Empty;
        public string Conteudo { get; init; } = string.Empty;
        public string? ImagemUrl { get; init; }
    }
}
