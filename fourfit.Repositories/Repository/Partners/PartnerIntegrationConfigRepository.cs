using fourfit.Domain.Entities.Partners;
using fourfit.Domain.Enumerables;
using fourfit.Domain.Intefaces.Partners;
using fourfit.Infra.Data.Contexto;
using fourfit.Repositories.Repository.Base;
using Microsoft.EntityFrameworkCore;

namespace fourfit.Repositories.Repository.Partners
{
    public class PartnerIntegrationConfigRepository
        : BaseRepository<PartnerIntegrationConfig>, IPartnerIntegrationConfigRepository
    {
        private readonly DataContexto _dataContexto;

        public PartnerIntegrationConfigRepository(DataContexto dataContexto) : base(dataContexto)
        {
            _dataContexto = dataContexto;
        }

        public async Task<IEnumerable<PartnerIntegrationConfig>> BuscarTodosAsync()
        {
            return await _dataContexto.Set<PartnerIntegrationConfig>()
                .AsNoTracking()
                .OrderBy(x => x.EstabelecimentoId)
                .ThenBy(x => x.Provider)
                .ThenBy(x => x.Environment)
                .ToListAsync();
        }

        public async Task<IEnumerable<PartnerIntegrationConfig>> BuscarPorContextoAsync(
            int empresaId,
            int estabelecimentoId)
        {
            return await _dataContexto.Set<PartnerIntegrationConfig>()
                .AsNoTracking()
                .Where(x =>
                    x.EmpresaId == empresaId &&
                    x.EstabelecimentoId == estabelecimentoId)
                .OrderBy(x => x.Provider)
                .ThenBy(x => x.Environment)
                .ToListAsync();
        }

        public async Task<PartnerIntegrationConfig?> BuscarPorIdAsync(long id)
        {
            return await _dataContexto.Set<PartnerIntegrationConfig>()
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<PartnerIntegrationConfig?> BuscarPorIdNoContextoAsync(
            long id,
            int empresaId,
            int estabelecimentoId)
        {
            return await _dataContexto.Set<PartnerIntegrationConfig>()
                .FirstOrDefaultAsync(x =>
                    x.Id == id &&
                    x.EmpresaId == empresaId &&
                    x.EstabelecimentoId == estabelecimentoId);
        }

        public async Task<IEnumerable<PartnerIntegrationConfig>> BuscarAtivasParaSincronizacaoAsync(int estabelecimentoId)
        {
            return await _dataContexto.Set<PartnerIntegrationConfig>()
                .AsNoTracking()
                .Where(x =>
                    x.EstabelecimentoId == estabelecimentoId &&
                    x.Enabled &&
                    x.SyncClasses)
                .OrderBy(x => x.Provider)
                .ToListAsync();
        }

        public async Task<PartnerIntegrationConfig?> BuscarAtivaPorEstabelecimentoAsync(
            int estabelecimentoId,
            PartnerProviderType provider)
        {
            return await _dataContexto.Set<PartnerIntegrationConfig>()
                .FirstOrDefaultAsync(x =>
                    x.EstabelecimentoId == estabelecimentoId &&
                    x.Provider == provider &&
                    x.Enabled);
        }

        public async Task<PartnerIntegrationConfig?> BuscarPorEstabelecimentoAsync(
            int estabelecimentoId,
            PartnerProviderType provider)
        {
            return await _dataContexto.Set<PartnerIntegrationConfig>()
                .Where(x =>
                    x.EstabelecimentoId == estabelecimentoId &&
                    x.Provider == provider)
                .OrderByDescending(x => x.Enabled)
                .ThenByDescending(x => x.UpdatedAt ?? x.CreatedAt)
                .FirstOrDefaultAsync();
        }

        public async Task<PartnerIntegrationConfig?> BuscarAtivaPorExternalPlaceAsync(
            string externalPlaceId,
            PartnerProviderType provider)
        {
            var normalizedPlaceId = externalPlaceId.Trim();

            return await _dataContexto.Set<PartnerIntegrationConfig>()
                .FirstOrDefaultAsync(x =>
                    x.Provider == provider &&
                    x.Enabled &&
                    x.ExternalPlaceId != null &&
                    x.ExternalPlaceId == normalizedPlaceId);
        }
    }
}
