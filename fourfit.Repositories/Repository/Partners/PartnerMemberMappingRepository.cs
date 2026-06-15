using fourfit.Domain.Entities.Partners;
using fourfit.Domain.Enumerables;
using fourfit.Domain.Intefaces.Partners;
using fourfit.Infra.Data.Contexto;
using fourfit.Repositories.Repository.Base;
using Microsoft.EntityFrameworkCore;

namespace fourfit.Repositories.Repository.Partners
{
    public class PartnerMemberMappingRepository
        : BaseRepository<PartnerMemberMapping>, IPartnerMemberMappingRepository
    {
        private readonly DataContexto _dataContexto;

        public PartnerMemberMappingRepository(DataContexto dataContexto) : base(dataContexto)
        {
            _dataContexto = dataContexto;
        }

        public async Task<PartnerMemberMapping?> BuscarPorExternalMemberAsync(string externalMemberId, PartnerProviderType provider)
        {
            var memberId = externalMemberId.Trim();

            return await _dataContexto.Set<PartnerMemberMapping>()
                .FirstOrDefaultAsync(x =>
                    x.Provider == provider &&
                    x.ExternalMemberId != null &&
                    x.ExternalMemberId == memberId);
        }

        public async Task<PartnerMemberMapping?> BuscarPorClienteAsync(long clienteAcademiaId, PartnerProviderType provider)
        {
            return await _dataContexto.Set<PartnerMemberMapping>()
                .FirstOrDefaultAsync(x =>
                    x.Provider == provider &&
                    x.ClienteAcademiaId == clienteAcademiaId);
        }
    }
}
