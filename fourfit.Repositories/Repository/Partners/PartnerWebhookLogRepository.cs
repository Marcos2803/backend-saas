using fourfit.Domain.Entities.Partners;
using fourfit.Domain.Enumerables;
using fourfit.Domain.Intefaces.Partners;
using fourfit.Infra.Data.Contexto;
using fourfit.Repositories.Repository.Base;
using Microsoft.EntityFrameworkCore;

namespace fourfit.Repositories.Repository.Partners
{
    public class PartnerWebhookLogRepository
        : BaseRepository<PartnerWebhookLog>, IPartnerWebhookLogRepository
    {
        private readonly DataContexto _dataContexto;

        public PartnerWebhookLogRepository(DataContexto dataContexto) : base(dataContexto)
        {
            _dataContexto = dataContexto;
        }

        public async Task<IEnumerable<PartnerWebhookLog>> BuscarTodosAsync(
            PartnerProviderType? provider = null,
            long? configId = null,
            int? estabelecimentoId = null,
            bool? processed = null,
            int take = 50)
        {
            var query = _dataContexto.Set<PartnerWebhookLog>().AsQueryable();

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

            if (processed.HasValue)
            {
                query = query.Where(x => x.Processed == processed.Value);
            }

            return await query
                .OrderByDescending(x => x.CreatedAt)
                .Take(take)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<PartnerWebhookLog?> BuscarPorIdAsync(long id)
        {
            return await _dataContexto.Set<PartnerWebhookLog>()
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<PartnerWebhookLog?> BuscarPorIdempotencyKeyAsync(string idempotencyKey, PartnerProviderType provider)
        {
            var normalizedKey = idempotencyKey.Trim();

            return await _dataContexto.Set<PartnerWebhookLog>()
                .FirstOrDefaultAsync(x =>
                    x.Provider == provider &&
                    x.IdempotencyKey != null &&
                    x.IdempotencyKey == normalizedKey);
        }
    }
}
