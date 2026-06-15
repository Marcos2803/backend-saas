using fourfit.Domain.Entities;
using fourfit.Domain.Intefaces.Base;

namespace fourfit.Domain.Intefaces
{
    public interface ITurmaAulaRepository : IBaseRepository<TurmaAula>
    {
        Task<IEnumerable<TurmaAula>> BuscarTodosAsync(
            string? search = null,
            int? estabelecimentoId = null,
            DateTime? dataAula = null);

        Task<TurmaAula?> BuscarPorIdAsync(long id);

        Task<bool> ExisteConflitoAsync(
            int estabelecimentoId,
            int funcionarioId,
            DateTime dataAula,
            TimeSpan horaInicio,
            TimeSpan horaFim,
            long? ignoreId = null);

        Task<bool> ExisteTurmaGeradaDaGradeAsync(
            long gradeHorarioId,
            DateTime dataAula,
            TimeSpan horaInicio,
            TimeSpan horaFim);
    }
}
