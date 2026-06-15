using fourfit.Core.Timeline.Contracts;

namespace fourfit.Core.Timeline
{
    public interface ITimelineReadService
    {
        Task<IReadOnlyCollection<TimelineItemDto>> ListarAlunoHomeAsync(
            int limit = 20,
            CancellationToken cancellationToken = default);
    }
}
