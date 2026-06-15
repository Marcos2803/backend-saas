using fourfit.Domain.Entities.Partners;
using fourfit.Domain.Enumerables;

namespace fourfit.Domain.Intefaces.Partners
{
    public interface IPartnerReservationMappingRepository
    {
        Task<PartnerReservationMapping?> BuscarPorReservaAsync(long reservaAulaId, PartnerProviderType provider);
        Task<PartnerReservationMapping?> BuscarPorExternalReservationAsync(string externalReservationId, PartnerProviderType provider);
        Task Cadastrar(PartnerReservationMapping entity);
        Task Atualizar(PartnerReservationMapping entity);
    }
}
