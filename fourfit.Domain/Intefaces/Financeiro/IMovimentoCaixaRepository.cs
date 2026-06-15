using fourfit.Domain.Entities.Financeiro;

namespace fourfit.Domain.Intefaces.Financeiro
{
    public interface IMovimentoCaixaRepository
    {
        Task<IEnumerable<MovimentoCaixa>> BuscarPorPeriodoAsync(long estabelecimentoId, DateTime inicio, DateTime fim);
        Task<IEnumerable<MovimentoCaixa>> BuscarPorContaReceberOuRecebimentosAsync(long contaReceberId, IEnumerable<long> recebimentoIds);
    }
}
