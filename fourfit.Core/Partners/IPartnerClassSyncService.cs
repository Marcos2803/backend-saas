using fourfit.Core.Partners.Contracts;
using fourfit.Domain.Enumerables;

namespace fourfit.Core.Partners
{
    public interface IPartnerClassSyncService
    {
        Task<PartnerClassPublishResultDto> SyncTurmaAsync(long turmaAulaId, PartnerProviderType provider);
        Task<IReadOnlyCollection<PartnerClassPublishResultDto>> SyncGradeAsync(long gradeHorarioId, PartnerProviderType provider);
    }
}
