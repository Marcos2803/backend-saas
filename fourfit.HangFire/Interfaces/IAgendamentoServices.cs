
using fourfit.Domain.Entities;

namespace fourfit.HangFire.Interfaces
{
    public interface IAgendamentoServices
    {
        Task<IEnumerable<Agendamentos>> BuscarAgendamentos();
    }
}
