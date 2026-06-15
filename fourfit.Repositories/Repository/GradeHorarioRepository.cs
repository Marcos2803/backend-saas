using fourfit.Domain.Entities;
using fourfit.Domain.Intefaces;
using fourfit.Infra.Data.Contexto;
using fourfit.Repositories.Repository.Base;
using Microsoft.EntityFrameworkCore;

namespace fourfit.Repositories.Repository
{
    public class GradeHorarioRepository : BaseRepository<GradeHorario>, IGradeHorarioRepository
    {
        private readonly DataContexto _dataContexto;

        public GradeHorarioRepository(DataContexto dataContexto) : base(dataContexto)
        {
            _dataContexto = dataContexto;
        }

        public async Task<IEnumerable<GradeHorario>> BuscarTodosAsync(
            string? search = null,
            int? estabelecimentoId = null)
        {
            var query = _dataContexto.Set<GradeHorario>()
                .Include(x => x.Estabelecimento)
                .Include(x => x.Modalidade)
                .Include(x => x.Funcionario)
                .Include(x => x.HorariosSemana)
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
                .OrderBy(x => x.Titulo)
                .ThenBy(x => x.DataInicioVigencia)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<GradeHorario?> BuscarPorIdAsync(long id)
        {
            return await _dataContexto.Set<GradeHorario>()
                .Include(x => x.Estabelecimento)
                .Include(x => x.Modalidade)
                .Include(x => x.Funcionario)
                .Include(x => x.HorariosSemana)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<bool> ExisteConflitoAsync(
            int estabelecimentoId,
            int funcionarioId,
            IEnumerable<GradeHorarioDiaSemana> horarios,
            long? ignoreId = null)
        {
            var query = _dataContexto.Set<GradeHorario>()
                .Include(x => x.HorariosSemana)
                .Where(x =>
                    x.EstabelecimentoId == estabelecimentoId &&
                    x.FuncionarioId == funcionarioId);

            if (ignoreId.HasValue)
            {
                query = query.Where(x => x.Id != ignoreId.Value);
            }

            var grades = await query
                .AsNoTracking()
                .ToListAsync();

            foreach (var grade in grades)
            {
                foreach (var horarioExistente in grade.HorariosSemana ?? [])
                {
                    foreach (var horarioNovo in horarios)
                    {
                        if (horarioExistente.DiaSemana != horarioNovo.DiaSemana)
                        {
                            continue;
                        }

                        if (
                            horarioNovo.HoraInicio < horarioExistente.HoraFim &&
                            horarioNovo.HoraFim > horarioExistente.HoraInicio)
                        {
                            return true;
                        }
                    }
                }
            }

            return false;
        }
    }
}
