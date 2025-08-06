using alcateiasolucoesemtecnoliga.Infra.Data.Contexto;
using alcateiasolucoesemtecnologia.Domain.Entities;
using alcateiasolucoesemtecnologia.Domain.Intefaces;
using alcateiasolucoesemtecnologia.Repositories.Repository.Base;
using Microsoft.EntityFrameworkCore;

namespace alcateiasolucoesemtecnologia.Repositories.Repository
{
    public class ClientesSistemasDashbordsRespository : BaseRepository<ClientesSistemasResultados>, IClienteSistemasDashboardsRepository
    {
        private readonly DataContexto _dataContexto;

        public ClientesSistemasDashbordsRespository(DataContexto dataContexto) : base(dataContexto)
        {
            _dataContexto = dataContexto;
        }

        public async Task<IEnumerable<ClientesSistemasResultados>> GetAll()
        {
            var resultado = await _dataContexto.ClientesSistemasResultados
                .FromSqlRaw("EXEC SpBuscarClienteDoSistema").ToListAsync();

            return resultado?.Any() == true ? resultado : [];

        }

        public async Task<IEnumerable<ClientesSistemasResultados>> GetDashboard()
        {
            var resultado = await _dataContexto.Set<ClientesSistemasResultados>().ToListAsync();
            if (resultado.Any())
            {
                return resultado;
            }
            return null;
        }

        public async Task<IEnumerable<ClienteSistemaResultadoDashboards>> TotalDashoards()
        {
            var resultado = await _dataContexto.ClienteSistemaResultadoDashboards
                .FromSqlRaw("EXEC SpBuscarClientesDashoard").ToListAsync();

            return resultado?.Any()== true ? resultado : [];
        }
    }
}
