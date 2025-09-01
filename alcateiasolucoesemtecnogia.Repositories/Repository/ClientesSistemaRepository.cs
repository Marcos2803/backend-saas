using alcateiasolucoesemtecnoliga.Infra.Data.Contexto;
using alcateiasolucoesemtecnologia.Domain.Entities;
using alcateiasolucoesemtecnologia.Domain.Intefaces;
using alcateiasolucoesemtecnologia.Repositories.Repository.Base;
using Microsoft.EntityFrameworkCore;

namespace alcateiasolucoesemtecnologia.Repositories.Repository
{
    public class ClientesSistemaRepository : BaseRepository<ClientesSistema>, IClientesSistemaRepository
    {
        private readonly DataContexto _dataContexto;

        public ClientesSistemaRepository(DataContexto dataContexto) : base(dataContexto)
        {
            _dataContexto = dataContexto;
        }

        public Task<IEnumerable<ClientesSistema>> BuscarPorFiltros()
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<ClientesSistema>> GetAll()
        {
            try
            {
                var resultado = await _dataContexto.Set<ClientesSistema>()
                                       .Include(x=>x.ClienteSistemaUsuarios)
                                       .ThenInclude(csu=>csu.Usuarios)
                                       .ToListAsync();
                if (resultado.Any() || resultado!=null)
                {
                    return resultado;
                }
                return null;
            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }
}
