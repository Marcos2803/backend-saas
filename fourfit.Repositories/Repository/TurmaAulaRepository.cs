using fourfit.Domain.Entities;
using fourfit.Domain.Intefaces;
using fourfit.Infra.Data.Contexto;
using fourfit.Repositories.Repository.Base;
using Microsoft.EntityFrameworkCore;

namespace fourfit.Repositories.Repository
{
    public class TurmaAulaRepository : BaseRepository<TurmaAula>, ITurmaAulaRepository
    {
        private readonly DataContexto _dataContexto;

        public TurmaAulaRepository(DataContexto dataContexto) : base(dataContexto)
        {
            _dataContexto = dataContexto;
        }

        public async Task<IEnumerable<TurmaAula>> BuscarTodosAsync(
            string? search = null,
            int? estabelecimentoId = null,
            DateTime? dataAula = null)
        {
            var query = _dataContexto.Set<TurmaAula>()
                .Include(x => x.Estabelecimento)
                .Include(x => x.Modalidade)
                .Include(x => x.Funcionario)
                .Include(x => x.GradeHorario)
                .AsQueryable();

            if (estabelecimentoId.HasValue && estabelecimentoId.Value > 0)
            {
                query = query.Where(x => x.EstabelecimentoId == estabelecimentoId.Value);
            }

            if (dataAula.HasValue)
            {
                var data = dataAula.Value.Date;
                query = query.Where(x => x.DataAula == data);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var termo = search.Trim().ToUpper();
                query = query.Where(x =>
                    (x.Titulo != null && x.Titulo.ToUpper().Contains(termo)) ||
                    (x.Descricao != null && x.Descricao.ToUpper().Contains(termo)) ||
                    (x.Modalidade != null && x.Modalidade.Descricao != null && x.Modalidade.Descricao.ToUpper().Contains(termo)) ||
                    (x.Funcionario != null && x.Funcionario.NomeFuncionario != null && x.Funcionario.NomeFuncionario.ToUpper().Contains(termo)));
            }

            return await query
                .OrderBy(x => x.DataAula)
                .ThenBy(x => x.HoraInicio)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<TurmaAula?> BuscarPorIdAsync(long id)
        {
            return await _dataContexto.Set<TurmaAula>()
                .Include(x => x.Estabelecimento)
                .Include(x => x.Modalidade)
                .Include(x => x.Funcionario)
                .Include(x => x.GradeHorario)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<bool> ExisteConflitoAsync(
            int estabelecimentoId,
            int funcionarioId,
            DateTime dataAula,
            TimeSpan horaInicio,
            TimeSpan horaFim,
            long? ignoreId = null)
        {
            var data = dataAula.Date;
            var query = _dataContexto.Set<TurmaAula>()
                .Where(x =>
                    x.EstabelecimentoId == estabelecimentoId &&
                    x.FuncionarioId == funcionarioId &&
                    x.DataAula == data);

            if (ignoreId.HasValue)
            {
                query = query.Where(x => x.Id != ignoreId.Value);
            }

            var turmasMesmoDia = await query
                .AsNoTracking()
                .ToListAsync();

            return turmasMesmoDia.Any(x =>
                horaInicio < x.HoraFim &&
                horaFim > x.HoraInicio);
        }

        public async Task<bool> ExisteTurmaGeradaDaGradeAsync(
            long gradeHorarioId,
            DateTime dataAula,
            TimeSpan horaInicio,
            TimeSpan horaFim)
        {
            var data = dataAula.Date;

            return await _dataContexto.Set<TurmaAula>()
                .AsNoTracking()
                .AnyAsync(x =>
                    x.GradeHorarioId == gradeHorarioId &&
                    x.DataAula == data &&
                    x.HoraInicio == horaInicio &&
                    x.HoraFim == horaFim);
        }
    }
}
