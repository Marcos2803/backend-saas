using fourfit.Domain.Entities.Contratos;
using fourfit.Domain.Intefaces;
using fourfit.Infra.Data.Contexto;
using fourfit.Repositories.Repository.Base;
using Microsoft.EntityFrameworkCore;

namespace fourfit.Repositories.Repository
{
    public class MensalidadeContratoRepository : BaseRepository<MensalidadeContrato>, IMensalidadeContratoRepository
    {
        private readonly DataContexto _dataContexto;

        public MensalidadeContratoRepository(DataContexto dataContexto) : base(dataContexto)
        {
            _dataContexto = dataContexto;
        }

        public async Task<MensalidadeContrato?> BuscarPorIdAsync(long id)
        {
            return await _dataContexto.Set<MensalidadeContrato>()
                .Include(x => x.ContratoAluno)
                    .ThenInclude(x => x.ClienteAcademia)
                .Include(x => x.ContratoAluno)
                    .ThenInclude(x => x.Plano)
                .Include(x => x.Pagamentos)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<MensalidadeContrato?> BuscarPorContaReceberIdAsync(long contaReceberId)
        {
            return await _dataContexto.Set<MensalidadeContrato>()
                .Include(x => x.ContratoAluno)
                    .ThenInclude(x => x.ClienteAcademia)
                .Include(x => x.ContratoAluno)
                    .ThenInclude(x => x.Plano)
                .Include(x => x.Pagamentos)
                .FirstOrDefaultAsync(x => x.ContaReceberId == contaReceberId);
        }

        public async Task<IEnumerable<MensalidadeContrato>> BuscarPorContasReceberIdsAsync(IEnumerable<long> contaReceberIds)
        {
            var ids = contaReceberIds
                .Distinct()
                .ToArray();

            if (ids.Length == 0)
            {
                return Array.Empty<MensalidadeContrato>();
            }

            return await _dataContexto.Set<MensalidadeContrato>()
                .Include(x => x.ContratoAluno)
                    .ThenInclude(x => x.ClienteAcademia)
                .Include(x => x.ContratoAluno)
                    .ThenInclude(x => x.Plano)
                .AsNoTracking()
                .Where(x => x.ContaReceberId.HasValue && ids.Contains(x.ContaReceberId.Value))
                .ToListAsync();
        }

        public async Task<MensalidadeContrato?> BuscarPorContratoESequenciaAsync(long contratoAlunoId, int sequenciaCompetencia)
        {
            return await _dataContexto.Set<MensalidadeContrato>()
                .Include(x => x.ContratoAluno)
                    .ThenInclude(x => x.ClienteAcademia)
                .Include(x => x.ContratoAluno)
                    .ThenInclude(x => x.Plano)
                .Include(x => x.Pagamentos)
                .FirstOrDefaultAsync(x =>
                    x.ContratoAlunoId == contratoAlunoId &&
                    x.SequenciaCompetencia == sequenciaCompetencia);
        }

        public async Task<IEnumerable<MensalidadeContrato>> BuscarPorContratoAsync(long contratoAlunoId)
        {
            return await _dataContexto.Set<MensalidadeContrato>()
                .Include(x => x.ContratoAluno)
                    .ThenInclude(x => x.ClienteAcademia)
                .Include(x => x.ContratoAluno)
                    .ThenInclude(x => x.Plano)
                .Include(x => x.Pagamentos)
                .Where(x => x.ContratoAlunoId == contratoAlunoId)
                .OrderBy(x => x.SequenciaCompetencia)
                .ToListAsync();
        }

        public async Task<IEnumerable<MensalidadeContrato>> BuscarPorContratosAsync(IEnumerable<long> contratoAlunoIds)
        {
            var ids = contratoAlunoIds
                .Distinct()
                .ToArray();

            if (ids.Length == 0)
            {
                return Array.Empty<MensalidadeContrato>();
            }

            return await _dataContexto.Set<MensalidadeContrato>()
                .Include(x => x.ContratoAluno)
                    .ThenInclude(x => x.ClienteAcademia)
                .Include(x => x.ContratoAluno)
                    .ThenInclude(x => x.Plano)
                .AsNoTracking()
                .Where(x => ids.Contains(x.ContratoAlunoId))
                .OrderBy(x => x.ContratoAlunoId)
                .ThenBy(x => x.SequenciaCompetencia)
                .ToListAsync();
        }

        public async Task<IEnumerable<MensalidadeContrato>> BuscarPorPeriodoAsync(long estabelecimentoId, DateTime inicio, DateTime fim)
        {
            return await _dataContexto.Set<MensalidadeContrato>()
                .Include(x => x.ContratoAluno)
                    .ThenInclude(x => x.ClienteAcademia)
                .Include(x => x.ContratoAluno)
                    .ThenInclude(x => x.Plano)
                .AsNoTracking()
                .Where(x =>
                    x.EstabelecimentoId == estabelecimentoId &&
                    x.DataCompetencia >= inicio &&
                    x.DataCompetencia <= fim)
                .OrderByDescending(x => x.DataCompetencia)
                .ToListAsync();
        }
    }
}
