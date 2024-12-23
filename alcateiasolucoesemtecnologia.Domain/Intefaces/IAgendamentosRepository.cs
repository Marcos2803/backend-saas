using alcateiasolucoesemtecnologia.Domain.Entities;
using alcateiasolucoesemtecnologia.Domain.Intefaces.Base;

namespace alcateiasolucoesemtecnologia.Domain.Intefaces
{
    public interface IAgendamentosRepository:IBaseRepository<Agendamentos>
    {
        Task<IEnumerable<Agendamentos>> GetStatus(int ClienteId, int statusId);
    }
}
