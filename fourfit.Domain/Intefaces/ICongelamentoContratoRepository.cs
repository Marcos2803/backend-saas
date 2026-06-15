using fourfit.Domain.Entities.Contratos;

namespace fourfit.Domain.Intefaces
{
    public interface ICongelamentoContratoRepository
    {
        Task<CongelamentoContrato?> BuscarAtivoAsync(long contratoAlunoId);
        Task<IEnumerable<CongelamentoContrato>> BuscarPorContratoAsync(long contratoAlunoId);
    }
}
