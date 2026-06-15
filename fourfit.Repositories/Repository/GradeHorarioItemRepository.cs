using fourfit.Domain.Entities;
using fourfit.Domain.Intefaces;
using fourfit.Infra.Data.Contexto;
using fourfit.Repositories.Repository.Base;
using Microsoft.EntityFrameworkCore;

namespace fourfit.Repositories.Repository
{
    public class GradeHorarioItemRepository : BaseRepository<GradeHorarioItem>, IGradeHorarioItemRepository
    {
        private readonly DataContexto _dataContexto;

        public GradeHorarioItemRepository(DataContexto dataContexto) : base(dataContexto)
        {
            _dataContexto = dataContexto;
        }

        public async Task<IEnumerable<GradeHorarioItem>> BuscarTodosAsync(
            string? search = null,
            int? estabelecimentoId = null)
        {
            var query = _dataContexto.Set<GradeHorarioItem>()
                .Include(x => x.Estabelecimento)
                .Include(x => x.Modalidade)
                .Include(x => x.Funcionario)
                .AsQueryable();

            if (estabelecimentoId.HasValue && estabelecimentoId.Value > 0)
            {
                query = query.Where(x => x.EstabelecimentoId == estabelecimentoId.Value);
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
                .OrderBy(x => x.DiaSemana)
                .ThenBy(x => x.HoraInicio)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<GradeHorarioItem?> BuscarPorIdAsync(long id)
        {
            return await _dataContexto.Set<GradeHorarioItem>()
                .Include(x => x.Estabelecimento)
                .Include(x => x.Modalidade)
                .Include(x => x.Funcionario)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<bool> ExisteConflitoAsync(
            int estabelecimentoId,
            int funcionarioId,
            int diaSemana,
            TimeSpan horaInicio,
            TimeSpan horaFim,
            long? ignoreId = null)
        {
            var query = _dataContexto.Set<GradeHorarioItem>()
                .Where(x =>
                    x.EstabelecimentoId == estabelecimentoId &&
                    x.FuncionarioId == funcionarioId &&
                    x.DiaSemana == diaSemana);

            if (ignoreId.HasValue)
            {
                query = query.Where(x => x.Id != ignoreId.Value);
            }

            var itens = await query
                .AsNoTracking()
                .ToListAsync();

            return itens.Any(x =>
                horaInicio < x.HoraFim &&
                horaFim > x.HoraInicio);
        }
    }
}
