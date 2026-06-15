namespace fourfit.Core.FeedInstitucional.Contracts
{
    public sealed class PublicarMeuFeedAlunoCommand
    {
        public string Conteudo { get; init; } = string.Empty;
        public string? ImagemUrl { get; init; }
    }
}
