using fourfit.Domain.Entities.Partners;
using fourfit.Domain.Enumerables;
using fourfit.Domain.Intefaces.Partners;
using fourfit.Infra.Data.Contexto;
using fourfit.Repositories.Repository.Base;
using Microsoft.EntityFrameworkCore;

namespace fourfit.Repositories.Repository.Partners
{
    public class PartnerReservationMappingRepository
        : BaseRepository<PartnerReservationMapping>, IPartnerReservationMappingRepository
    {
        private readonly DataContexto _dataContexto;

        public PartnerReservationMappingRepository(DataContexto dataContexto) : base(dataContexto)
        {
            _dataContexto = dataContexto;
        }

        public async Task<PartnerReservationMapping?> BuscarPorReservaAsync(long reservaAulaId, PartnerProviderType provider)
        {
            return await _dataContexto.Set<PartnerReservationMapping>()
                .FirstOrDefaultAsync(x => x.ReservaAulaId == reservaAulaId && x.Provider == provider);
        }

        public async Task<PartnerReservationMapping?> BuscarPorExternalReservationAsync(string externalReservationId, PartnerProviderType provider)
        {
            var reservationId = externalReservationId.Trim();

            return await _dataContexto.Set<PartnerReservationMapping>()
                .FirstOrDefaultAsync(x =>
                    x.Provider == provider &&
                    x.ExternalReservationId != null &&
                    x.ExternalReservationId == reservationId);
        }
    }
}
