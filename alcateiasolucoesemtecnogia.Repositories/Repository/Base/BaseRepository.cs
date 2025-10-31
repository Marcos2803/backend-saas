using alcateiasolucoesemtecnoliga.Infra.Data.Contexto;
using alcateiasolucoesemtecnologia.Domain.Intefaces.Base;
using Microsoft.EntityFrameworkCore;

namespace alcateiasolucoesemtecnologia.Repositories.Repository.Base
{
    public class BaseRepository<TEntity> : IBaseRepository<TEntity>, IDisposable where TEntity : class
    {
        private readonly DataContexto _dataContexto;

        public BaseRepository(DataContexto dataContexto)
        {
            _dataContexto = dataContexto;
        }
        public async Task Atualizar(TEntity entity)
        {
            _dataContexto.Set<TEntity>().Update(entity);
           // await SaveChangesAsync();
        }

        public async Task<TEntity> BuscarPorId(string Id)
        {
            return await _dataContexto.Set<TEntity>()
                .AsNoTracking()
                .FirstAsync(x=>Id.Contains(Id));
        }

        public Task<IEnumerable<TEntity>> BuscarPorTexto(string texto)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<TEntity>> BuscarTodos()
        {
            return await _dataContexto.Set<TEntity>().AsNoTracking().ToListAsync();
        }

        public async Task Cadastrar(TEntity entity)
        {
            await _dataContexto.Set<TEntity>().AddAsync(entity);
            await SaveChangesAsync();
        }

       
        public async Task Excluir(int Id)
        {
            var entidade = await _dataContexto.Set<TEntity>().FindAsync(Id);

            if (entidade == null)
                throw new InvalidOperationException($"Entidade com ID {Id} não encontrada.");

            _dataContexto.Remove(entidade);
            await SaveChangesAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _dataContexto.SaveChangesAsync();
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        private bool _disposed = false;
        protected virtual void Dispose(bool disposing)
        {
            if (_disposed)
            {
                return;
            }

            if (disposing)
            {
                // TODO: dispose managed state (managed objects).
            }

            // TODO: free unmanaged resources (unmanaged objects) and override a finalizer below.
            // TODO: set large fields to null.

            _disposed = true;
        }

        public async Task<long> CadastrarComRetorno(TEntity entity)
        {
            await _dataContexto.Set<TEntity>().AddAsync(entity);
            await SaveChangesAsync();

            var idProperty = typeof(TEntity).GetProperty("Id");
            if (idProperty == null)
                throw new InvalidOperationException("A entidade não possui uma propriedade 'Id'.");

            return (long)idProperty.GetValue(entity);
        }

       
    }
}
