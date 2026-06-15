using fourfit.Domain.Entities.Partners;
using fourfit.Domain.Enumerables;
using fourfit.Domain.Intefaces.Partners;
using fourfit.Infra.Data.Contexto;
using fourfit.Repositories.Repository.Base;
using Microsoft.EntityFrameworkCore;

namespace fourfit.Repositories.Repository.Partners
{
    public class PartnerCheckinMappingRepository
        : BaseRepository<PartnerCheckinMapping>, IPartnerCheckinMappingRepository
    {
        private readonly DataContexto _dataContexto;

        public PartnerCheckinMappingRepository(DataContexto dataContexto) : base(dataContexto)
        {
            _dataContexto = dataContexto;
        }

        public async Task<PartnerCheckinMapping?> BuscarPorCheckinAsync(long checkinId, PartnerProviderType provider)
        {
            return await _dataContexto.Set<PartnerCheckinMapping>()
                .FirstOrDefaultAsync(x => x.CheckinId == checkinId && x.Provider == provider);
        }

        public async Task<PartnerCheckinMapping?> BuscarPorExternalCheckinAsync(string externalCheckinId, PartnerProviderType provider)
        {
            var normalizedCheckinId = externalCheckinId.Trim();

            return await _dataContexto.Set<PartnerCheckinMapping>()
                .FirstOrDefaultAsync(x =>
                    x.Provider == provider &&
                    x.ExternalCheckinId != null &&
                    x.ExternalCheckinId == normalizedCheckinId);
        }
    }
}
