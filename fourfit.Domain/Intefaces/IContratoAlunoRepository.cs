using fourfit.Domain.Entities.Contratos;

namespace fourfit.Domain.Intefaces
{
    public interface IContratoAlunoRepository
    {
        Task<ContratoAluno?> BuscarPorIdAsync(long id);
        Task<ContratoAluno?> BuscarPorPlanoAlunoIdAsync(long planoAlunoId);
        Task<IEnumerable<ContratoAluno>> BuscarPorPlanosAlunoIdsAsync(IEnumerable<long> planoAlunoIds);
        Task<IEnumerable<ContratoAluno>> BuscarPorClienteAsync(long clienteId);
        Task<ContratoAluno?> BuscarContratoVigenteAsync(long clienteId, int empresaId, int estabelecimentoId);
        Task<IEnumerable<ContratoAluno>> BuscarAtivosNoContextoAsync(
            long clienteId,
            int empresaId,
            int estabelecimentoId,
            long? ignoreId = null);
    }
}
