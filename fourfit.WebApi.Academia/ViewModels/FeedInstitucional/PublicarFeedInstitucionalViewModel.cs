namespace fourfit.WebApi.Academia.ViewModels.FeedInstitucional
{
    public class PublicarFeedInstitucionalViewModel
    {
        public string Categoria { get; set; } = string.Empty;
        public string Titulo { get; set; } = string.Empty;
        public string Conteudo { get; set; } = string.Empty;
        public string? ImagemUrl { get; set; }
    }
}
