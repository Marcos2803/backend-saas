using fourfit.Core.Financeiro.Contracts;
using fourfit.Domain.Entities.Financeiro;

namespace fourfit.Core.Financeiro
{
    public interface IFinanceiroRecebimentoService
    {
        Task<Recebimento> RegistrarAsync(RegistrarRecebimentoCommand command);
    }
}
