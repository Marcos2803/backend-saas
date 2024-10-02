using alcateiasolucoesemtecnoliga.Infra.Data.Contexto;
using alcateiasolucoesemtecnologia.Domain.Intefaces.Base;

namespace alcateiasolucoesemtecnologia.Repositories.Repository.Base
{
    public class BaseRepository<TEntity> : IBaseRepository<TEntity>, IDisposable where TEntity : class
    {
        private readonly DataContexto _dataContexto;

        public BaseRepository(DataContexto dataContexto)
        {
            _dataContexto = dataContexto;
        }
        public Task Atualizar(TEntity entity)
        {
            throw new NotImplementedException();
        }

        public Task<TEntity> BuscarPorId(string Id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<TEntity>> BuscarPorTexto(string texto)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<TEntity>> BuscarTodos()
        {
            throw new NotImplementedException();
        }

        public Task Cadastrar(TEntity entity)
        {
            throw new NotImplementedException();
        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }

        public Task Excluir(int Id)
        {
            throw new NotImplementedException();
        }
    }
}
