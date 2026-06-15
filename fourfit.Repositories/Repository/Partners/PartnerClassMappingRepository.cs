using fourfit.Domain.Entities.Partners;
using fourfit.Domain.Enumerables;
using fourfit.Domain.Intefaces.Partners;
using fourfit.Infra.Data.Contexto;
using fourfit.Repositories.Repository.Base;
using Microsoft.EntityFrameworkCore;

namespace fourfit.Repositories.Repository.Partners
{
    public class PartnerClassMappingRepository
        : BaseRepository<PartnerClassMapping>, IPartnerClassMappingRepository
    {
        private readonly DataContexto _dataContexto;

        public PartnerClassMappingRepository(DataContexto dataContexto) : base(dataContexto)
        {
            _dataContexto = dataContexto;
        }

        public async Task<PartnerClassMapping?> BuscarPorTurmaAsync(long turmaAulaId, PartnerProviderType provider)
        {
            return await _dataContexto.Set<PartnerClassMapping>()
                .FirstOrDefaultAsync(x => x.TurmaAulaId == turmaAulaId && x.Provider == provider);
        }

        public async Task<PartnerClassMapping?> BuscarPorExternalOccurrenceAsync(string externalOccurrenceId, PartnerProviderType provider)
        {
            var occurrenceId = externalOccurrenceId.Trim();

            return await _dataContexto.Set<PartnerClassMapping>()
                .FirstOrDefaultAsync(x =>
                    x.Provider == provider &&
                    x.ExternalOccurrenceId != null &&
                    x.ExternalOccurrenceId == occurrenceId);
        }

        public async Task<PartnerClassMapping?> BuscarPorExternalEventAsync(string externalEventId, PartnerProviderType provider)
        {
            var eventId = externalEventId.Trim();

            return await _dataContexto.Set<PartnerClassMapping>()
                .FirstOrDefaultAsync(x =>
                    x.Provider == provider &&
                    x.ExternalEventId != null &&
                    x.ExternalEventId == eventId);
        }
    }
}
