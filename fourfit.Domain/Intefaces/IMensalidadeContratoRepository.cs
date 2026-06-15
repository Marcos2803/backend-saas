using fourfit.Domain.Entities.Contratos;

namespace fourfit.Domain.Intefaces
{
    public interface IMensalidadeContratoRepository
    {
        Task<MensalidadeContrato?> BuscarPorIdAsync(long id);
        Task<MensalidadeContrato?> BuscarPorContaReceberIdAsync(long contaReceberId);
        Task<IEnumerable<MensalidadeContrato>> BuscarPorContasReceberIdsAsync(IEnumerable<long> contaReceberIds);
        Task<MensalidadeContrato?> BuscarPorContratoESequenciaAsync(long contratoAlunoId, int sequenciaCompetencia);
        Task<IEnumerable<MensalidadeContrato>> BuscarPorContratoAsync(long contratoAlunoId);
        Task<IEnumerable<MensalidadeContrato>> BuscarPorContratosAsync(IEnumerable<long> contratoAlunoIds);
        Task<IEnumerable<MensalidadeContrato>> BuscarPorPeriodoAsync(long estabelecimentoId, DateTime inicio, DateTime fim);
    }
}
