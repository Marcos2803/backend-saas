using alcateiasolucoesemtecnoliga.Infra.Data.Contexto;
using alcateiasolucoesemtecnologia.Domain.Entities.Account;
using alcateiasolucoesemtecnologia.Domain.Intefaces;
using alcateiasolucoesemtecnologia.Repositories.Repository.Base;
using Microsoft.EntityFrameworkCore;

namespace alcateiasolucoesemtecnologia.Repositories.Repository
{
    public class UsuarioTipoServicosRepository : BaseRepository<Usuarios>, IUsuariosTipoServicosRepository
    {
        private readonly DataContexto _dataContexto;

        public UsuarioTipoServicosRepository(DataContexto dataContexto) : base(dataContexto)
        {
            _dataContexto = dataContexto;
        }
        public async Task<IEnumerable<Usuarios>> BuscarUsuarios()
        {
            try
            {
                var result = await _dataContexto.Set<Usuarios>()
                    .Include(t => t.TipoConta)
                    .Include(g=>g.Generos)
                    .Where(x=>x.isDeletado == false)
                    .ToListAsync();

                return result;
              
            }
            catch (Exception ex)
            {

                throw new Exception($"Erro ao buscar usuários: {ex.Message}", ex);
            }
        }
        
        public async Task<IEnumerable<Usuarios>> BuscarUsuariosPorStatus(int status)
        {
            try
            {
                var result = await _dataContexto.Set<Usuarios>()
                    .Where(X => X.EmailConfirmed == Convert.ToBoolean(status)
                    && X.isDeletado == false)
                    .Include(t => t.TipoConta)
                    .Include(g=>g.Generos)
                    .ToListAsync();

                return result;

            }
            catch (Exception ex)
            {

                throw new Exception($"Erro ao buscar usuários: {ex.Message}", ex);
            }
        }
    }
}
