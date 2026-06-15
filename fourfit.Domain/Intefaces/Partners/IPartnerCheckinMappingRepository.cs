using fourfit.Domain.Entities.Partners;
using fourfit.Domain.Enumerables;

namespace fourfit.Domain.Intefaces.Partners
{
    public interface IPartnerCheckinMappingRepository
    {
        Task<PartnerCheckinMapping?> BuscarPorCheckinAsync(long checkinId, PartnerProviderType provider);
        Task<PartnerCheckinMapping?> BuscarPorExternalCheckinAsync(string externalCheckinId, PartnerProviderType provider);
        Task Cadastrar(PartnerCheckinMapping entity);
        Task Atualizar(PartnerCheckinMapping entity);
    }
}
