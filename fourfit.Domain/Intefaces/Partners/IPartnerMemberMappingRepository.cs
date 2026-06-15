using fourfit.Domain.Entities.Partners;
using fourfit.Domain.Enumerables;

namespace fourfit.Domain.Intefaces.Partners
{
    public interface IPartnerMemberMappingRepository
    {
        Task<PartnerMemberMapping?> BuscarPorExternalMemberAsync(string externalMemberId, PartnerProviderType provider);
        Task<PartnerMemberMapping?> BuscarPorClienteAsync(long clienteAcademiaId, PartnerProviderType provider);
        Task Cadastrar(PartnerMemberMapping entity);
        Task Atualizar(PartnerMemberMapping entity);
    }
}
