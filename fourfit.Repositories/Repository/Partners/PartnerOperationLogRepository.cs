using fourfit.Domain.Entities.Partners;
using fourfit.Domain.Enumerables;
using fourfit.Domain.Intefaces.Partners;
using fourfit.Infra.Data.Contexto;
using fourfit.Repositories.Repository.Base;
using Microsoft.EntityFrameworkCore;

namespace fourfit.Repositories.Repository.Partners
{
    public class PartnerOperationLogRepository
        : BaseRepository<PartnerOperationLog>, IPartnerOperationLogRepository
    {
        private readonly DataContexto _dataContexto;

        public PartnerOperationLogRepository(DataContexto dataContexto) : base(dataContexto)
        {
            _dataContexto = dataContexto;
        }

        public async Task<IEnumerable<PartnerOperationLog>> BuscarTodosAsync(
            PartnerProviderType? provider = null,
            long? configId = null,
            int? estabelecimentoId = null,
            PartnerOperationDecisionType? decisionType = null,
            int take = 100)
        {
            var query = _dataContexto.Set<PartnerOperationLog>().AsQueryable();

            if (provider.HasValue)
            {
                query = query.Where(x => x.Provider == provider.Value);
            }

            if (configId.HasValue)
            {
                query = query.Where(x => x.ConfigId == configId.Value);
            }

            if (estabelecimentoId.HasValue)
            {
                query = query.Where(x => x.EstabelecimentoId == estabelecimentoId.Value);
            }

            if (decisionType.HasValue)
            {
                query = query.Where(x => x.DecisionType == decisionType.Value);
            }

            return await query
                .OrderByDescending(x => x.CreatedAt)
                .Take(take)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<PartnerOperationLog?> BuscarPorIdAsync(long id)
        {
            return await _dataContexto.Set<PartnerOperationLog>()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<IEnumerable<PartnerOperationLog>> BuscarPorWebhookAsync(long webhookLogId)
        {
            return await _dataContexto.Set<PartnerOperationLog>()
                .Where(x => x.WebhookLogId == webhookLogId)
                .OrderByDescending(x => x.CreatedAt)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
