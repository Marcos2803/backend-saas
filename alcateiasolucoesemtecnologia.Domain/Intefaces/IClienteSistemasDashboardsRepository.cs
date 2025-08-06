using alcateiasolucoesemtecnologia.Domain.Entities;
using alcateiasolucoesemtecnologia.Domain.Intefaces.Base;

namespace alcateiasolucoesemtecnologia.Domain.Intefaces
{
    public interface IClienteSistemasDashboardsRepository:IBaseRepository<ClientesSistemasResultados>
    {
        Task<IEnumerable<ClientesSistemasResultados>> GetAll();
        Task<IEnumerable<ClienteSistemaResultadoDashboards>> TotalDashoards();
        Task<IEnumerable<ClientesSistemasResultados>> GetDashboard();
    }
}
