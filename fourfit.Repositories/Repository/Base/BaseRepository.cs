
using fourfit.Domain.Intefaces.Base;
using fourfit.Infra.Data.Contexto;
using Microsoft.EntityFrameworkCore;

namespace fourfit.Repositories.Repository.Base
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
            var key = _dataContexto.Model.FindEntityType(typeof(TEntity))?.FindPrimaryKey();

            if (key == null || key.Properties.Count != 1)
                throw new InvalidOperationException(
                    $"A entidade {typeof(TEntity).Name} nao possui uma chave primaria simples configurada.");

            var keyProperty = key.Properties[0];
            object keyValue = Id;

            if (keyProperty.ClrType != typeof(string))
            {
                keyValue = Convert.ChangeType(Id, keyProperty.ClrType);
            }

            var entity = await _dataContexto.Set<TEntity>().FindAsync(new[] { keyValue });

            if (entity == null)
                throw new InvalidOperationException(
                    $"Entidade {typeof(TEntity).Name} com id {Id} nao encontrada.");

            return entity;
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

       
        public async Task Excluir(object Id)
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

        public async Task<TEntity> Filtros(TEntity entity)
        {
            var query = _dataContexto.Set<TEntity>().AsQueryable();
            var properties = typeof(TEntity).GetProperties();

            foreach (var prop in properties)
            {
                var value = prop.GetValue(entity);
                if (value != null && !IsDefaultValue(value))
                {
                    query = query.Where(e => EF.Property<object>(e, prop.Name).Equals(value));
                }
            }

            return await query.AsNoTracking().FirstOrDefaultAsync();

        }

        private static bool IsDefaultValue(object value)
        {
            var type = value.GetType();
            return value.Equals(Activator.CreateInstance(type));
        }

        public async Task<TEntity> BuscarPorId(object Id)
        {
            var key = _dataContexto.Model.FindEntityType(typeof(TEntity))?.FindPrimaryKey();

            if (key == null)
                throw new InvalidOperationException($"A entidade {typeof(TEntity).Name} não possui chave primária configurada.");

            // FindAsync aceita array para chaves compostas
            return await _dataContexto.Set<TEntity>().FindAsync(new[] { Id });
        }
    }
}
