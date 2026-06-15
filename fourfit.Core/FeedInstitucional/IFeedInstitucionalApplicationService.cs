using fourfit.Core.FeedInstitucional.Contracts;

namespace fourfit.Core.FeedInstitucional
{
    public interface IFeedInstitucionalApplicationService
    {
        Task<IReadOnlyCollection<FeedInstitucionalItemDto>> ListarParaAlunoAsync(
            int limit = 20,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyCollection<FeedInstitucionalItemDto>> ListarMeuFeedAlunoAsync(
            int limit = 20,
            CancellationToken cancellationToken = default);

        Task<FeedInstitucionalItemDto> PublicarAsync(
            PublicarFeedInstitucionalCommand command,
            CancellationToken cancellationToken = default);

        Task<FeedInstitucionalItemDto> PublicarComoAlunoAsync(
            PublicarMeuFeedAlunoCommand command,
            CancellationToken cancellationToken = default);
    }
}
