using fourfit.Core.Financeiro.Contracts;
using fourfit.Domain.Entities.Financeiro;

namespace fourfit.Core.Financeiro
{
    public interface IFinanceiroParceirosService
    {
        Task<ContaReceber> RegistrarReceitaAsync(RegistrarReceitaParceiroCommand command);
    }
}
