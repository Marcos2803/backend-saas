using fourfit.Domain.Entities.Contratos;
using fourfit.Domain.Enumerables;
using fourfit.Domain.Intefaces;
using fourfit.Infra.Data.Contexto;
using fourfit.Repositories.Repository.Base;
using Microsoft.EntityFrameworkCore;

namespace fourfit.Repositories.Repository
{
    public class ContratoAlunoRepository : BaseRepository<ContratoAluno>, IContratoAlunoRepository
    {
        private readonly DataContexto _dataContexto;

        public ContratoAlunoRepository(DataContexto dataContexto) : base(dataContexto)
        {
            _dataContexto = dataContexto;
        }

        public async Task<ContratoAluno?> BuscarPorIdAsync(long id)
        {
            return await _dataContexto.Set<ContratoAluno>()
                .Include(x => x.ClienteAcademia)
                .Include(x => x.Plano)
                .Include(x => x.PlanoAlunoCompatibilidade)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<ContratoAluno?> BuscarPorPlanoAlunoIdAsync(long planoAlunoId)
        {
            return await _dataContexto.Set<ContratoAluno>()
                .Include(x => x.ClienteAcademia)
                .Include(x => x.Plano)
                .Include(x => x.PlanoAlunoCompatibilidade)
                .FirstOrDefaultAsync(x => x.PlanoAlunoId == planoAlunoId);
        }

        public async Task<IEnumerable<ContratoAluno>> BuscarPorPlanosAlunoIdsAsync(IEnumerable<long> planoAlunoIds)
        {
            var ids = planoAlunoIds
                .Distinct()
                .ToArray();

            if (ids.Length == 0)
            {
                return Array.Empty<ContratoAluno>();
            }

            return await _dataContexto.Set<ContratoAluno>()
                .Include(x => x.ClienteAcademia)
                .Include(x => x.Plano)
                .Include(x => x.PlanoAlunoCompatibilidade)
                .AsNoTracking()
                .Where(x => x.PlanoAlunoId.HasValue && ids.Contains(x.PlanoAlunoId.Value))
                .OrderByDescending(x => x.DataInicio)
                .ToListAsync();
        }

        public async Task<IEnumerable<ContratoAluno>> BuscarPorClienteAsync(long clienteId)
        {
            return await _dataContexto.Set<ContratoAluno>()
                .Include(x => x.ClienteAcademia)
                .Include(x => x.Plano)
                .Include(x => x.PlanoAlunoCompatibilidade)
                .Where(x => x.ClienteAcademiaId == clienteId)
                .OrderByDescending(x => x.DataInicio)
                .ToListAsync();
        }

        public async Task<ContratoAluno?> BuscarContratoVigenteAsync(long clienteId, int empresaId, int estabelecimentoId)
        {
            return await _dataContexto.Set<ContratoAluno>()
                .Include(x => x.ClienteAcademia)
                .Include(x => x.Plano)
                .Include(x => x.PlanoAlunoCompatibilidade)
                .Where(x =>
                    x.ClienteAcademiaId == clienteId &&
                    x.EmpresaId == empresaId &&
                    x.EstabelecimentoId == estabelecimentoId &&
                    x.StatusContrato == StatusContratoEnum.Ativo)
                .OrderByDescending(x => x.DataInicio)
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<ContratoAluno>> BuscarAtivosNoContextoAsync(
            long clienteId,
            int empresaId,
            int estabelecimentoId,
            long? ignoreId = null)
        {
            var query = _dataContexto.Set<ContratoAluno>()
                .Include(x => x.PlanoAlunoCompatibilidade)
                .Where(x =>
                    x.ClienteAcademiaId == clienteId &&
                    x.EmpresaId == empresaId &&
                    x.EstabelecimentoId == estabelecimentoId &&
                    x.StatusContrato == StatusContratoEnum.Ativo);

            if (ignoreId.HasValue)
            {
                query = query.Where(x => x.Id != ignoreId.Value);
            }

            return await query.ToListAsync();
        }
    }
}
