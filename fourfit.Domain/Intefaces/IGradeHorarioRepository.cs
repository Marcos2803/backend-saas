using fourfit.Domain.Entities;
using fourfit.Domain.Intefaces.Base;

namespace fourfit.Domain.Intefaces
{
    public interface IGradeHorarioRepository : IBaseRepository<GradeHorario>
    {
        Task<IEnumerable<GradeHorario>> BuscarTodosAsync(
            string? search = null,
            int? estabelecimentoId = null);

        Task<GradeHorario?> BuscarPorIdAsync(long id);

        Task<bool> ExisteConflitoAsync(
            int estabelecimentoId,
            int funcionarioId,
            IEnumerable<GradeHorarioDiaSemana> horarios,
            long? ignoreId = null);
    }
}
