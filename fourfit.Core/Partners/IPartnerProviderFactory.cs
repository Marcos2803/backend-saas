using fourfit.Domain.Enumerables;

namespace fourfit.Core.Partners
{
    public interface IPartnerProviderFactory
    {
        IPartnerProvider Resolve(PartnerProviderType providerType);
    }
}
