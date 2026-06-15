using fourfit.Domain.Entities.Contratos;
using fourfit.Domain.Intefaces;
using fourfit.Infra.Data.Contexto;
using fourfit.Repositories.Repository.Base;
using Microsoft.EntityFrameworkCore;

namespace fourfit.Repositories.Repository
{
    public class CongelamentoContratoRepository : BaseRepository<CongelamentoContrato>, ICongelamentoContratoRepository
    {
        private readonly DataContexto _dataContexto;

        public CongelamentoContratoRepository(DataContexto dataContexto) : base(dataContexto)
        {
            _dataContexto = dataContexto;
        }

        public async Task<CongelamentoContrato?> BuscarAtivoAsync(long contratoAlunoId)
        {
            return await _dataContexto.Set<CongelamentoContrato>()
                .Where(x => x.ContratoAlunoId == contratoAlunoId && x.EncerradoEm == null)
                .OrderByDescending(x => x.DataInicioCongelamento)
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<CongelamentoContrato>> BuscarPorContratoAsync(long contratoAlunoId)
        {
            return await _dataContexto.Set<CongelamentoContrato>()
                .Where(x => x.ContratoAlunoId == contratoAlunoId)
                .OrderByDescending(x => x.DataInicioCongelamento)
                .ToListAsync();
        }
    }
}
