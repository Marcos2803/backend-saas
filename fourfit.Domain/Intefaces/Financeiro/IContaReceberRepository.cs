using fourfit.Domain.Entities.Financeiro;

namespace fourfit.Domain.Intefaces.Financeiro
{
    public interface IContaReceberRepository
    {
        Task<ContaReceber?> BuscarPorIdAsync(long id);
        Task<IEnumerable<ContaReceber>> BuscarPorIdsAsync(IEnumerable<long> ids);
        Task<IEnumerable<ContaReceber>> BuscarPorPeriodoAsync(long estabelecimentoId, DateTime inicio, DateTime fim);
        Task<IEnumerable<ContaReceber>> BuscarEmAbertoAsync(long estabelecimentoId);
    }
}
