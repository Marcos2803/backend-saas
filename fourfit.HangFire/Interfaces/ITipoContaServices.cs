

using fourfit.Domain.Entities.Account;

namespace fourfit.HangFire.Interfaces
{
    public interface ITipoContaServices
    {
        Task<IEnumerable<TipoConta>> BuscarTipoConta();
    }
}
