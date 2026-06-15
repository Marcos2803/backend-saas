using fourfit.Domain.Entities.Financeiro;

namespace fourfit.Domain.Intefaces.Financeiro
{
    public interface IContaPagarRepository
    {
        Task<ContaPagar?> BuscarPorIdAsync(long id);
        Task<IEnumerable<ContaPagar>> BuscarPorPeriodoAsync(long estabelecimentoId, DateTime inicio, DateTime fim);
    }
}
