using fourfit.Domain.Entities;
using fourfit.Domain.Intefaces.Base;

namespace fourfit.Domain.Intefaces
{
    public interface IGradeHorarioItemRepository : IBaseRepository<GradeHorarioItem>
    {
        Task<IEnumerable<GradeHorarioItem>> BuscarTodosAsync(
            string? search = null,
            int? estabelecimentoId = null);

        Task<GradeHorarioItem?> BuscarPorIdAsync(long id);

        Task<bool> ExisteConflitoAsync(
            int estabelecimentoId,
            int funcionarioId,
            int diaSemana,
            TimeSpan horaInicio,
            TimeSpan horaFim,
            long? ignoreId = null);
    }
}
