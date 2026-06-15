using fourfit.Domain.Enumerables;

namespace fourfit.Core.Partners.Services
{
    public sealed class PartnerProviderFactory : IPartnerProviderFactory
    {
        private readonly IReadOnlyDictionary<PartnerProviderType, IPartnerProvider> _providers;

        public PartnerProviderFactory(IEnumerable<IPartnerProvider> providers)
        {
            _providers = providers.ToDictionary(x => x.ProviderType, x => x);
        }

        public IPartnerProvider Resolve(PartnerProviderType providerType)
        {
            if (_providers.TryGetValue(providerType, out var provider))
            {
                return provider;
            }

            throw new NotSupportedException(
                $"Nenhum provider foi registrado para {providerType}.");
        }
    }
}
