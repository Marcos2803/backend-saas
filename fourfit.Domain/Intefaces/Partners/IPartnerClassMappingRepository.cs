using fourfit.Domain.Entities.Partners;
using fourfit.Domain.Enumerables;

namespace fourfit.Domain.Intefaces.Partners
{
    public interface IPartnerClassMappingRepository
    {
        Task<PartnerClassMapping?> BuscarPorTurmaAsync(long turmaAulaId, PartnerProviderType provider);
        Task<PartnerClassMapping?> BuscarPorExternalOccurrenceAsync(string externalOccurrenceId, PartnerProviderType provider);
        Task<PartnerClassMapping?> BuscarPorExternalEventAsync(string externalEventId, PartnerProviderType provider);
        Task Cadastrar(PartnerClassMapping entity);
        Task Atualizar(PartnerClassMapping entity);
    }
}
