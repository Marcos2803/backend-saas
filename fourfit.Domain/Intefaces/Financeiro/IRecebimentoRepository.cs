using fourfit.Domain.Entities.Financeiro;

namespace fourfit.Domain.Intefaces.Financeiro
{
    public interface IRecebimentoRepository
    {
        Task<Recebimento?> BuscarPorIdAsync(long id);
        Task<IEnumerable<Recebimento>> BuscarPorContaAsync(long contaReceberId);
        Task<IEnumerable<Recebimento>> BuscarPorContasAsync(IEnumerable<long> contaReceberIds);
        Task<IEnumerable<Recebimento>> BuscarPorPeriodoAsync(long estabelecimentoId, DateTime inicio, DateTime fim);
    }
}
