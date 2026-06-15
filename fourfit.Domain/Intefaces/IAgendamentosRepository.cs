
using fourfit.Domain.Entities;
using fourfit.Domain.Intefaces.Base;

namespace fourfit.Domain.Intefaces
{
    public interface IAgendamentosRepository:IBaseRepository<Agendamentos>
    {
        Task<IEnumerable<Agendamentos>> GetStatus(int ClienteId, int statusId);
    }
}
