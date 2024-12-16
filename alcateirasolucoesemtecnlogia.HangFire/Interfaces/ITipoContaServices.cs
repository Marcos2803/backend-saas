using alcateiasolucoesemtecnologia.Domain.Entities.Account;

namespace alcateirasolucoesemtecnlogia.HangFire.Interfaces
{
    public interface ITipoContaServices
    {
        Task<IEnumerable<TipoConta>> BuscarTipoConta();
    }
}
