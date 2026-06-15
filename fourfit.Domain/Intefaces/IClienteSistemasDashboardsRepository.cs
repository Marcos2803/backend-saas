using fourfit.Domain.Entities;
using fourfit.Domain.Intefaces.Base;

namespace fourfit.Domain.Intefaces
{
    public interface IClienteSistemasDashboardsRepository:IBaseRepository<ClientesSistemasResultados>
    {
        Task<IEnumerable<ClientesSistemasResultados>> GetAll();
        Task<IEnumerable<ClienteSistemaResultadoDashboards>> TotalDashoards();
        Task<IEnumerable<ClientesSistemasResultados>> GetDashboard();
    }
}
