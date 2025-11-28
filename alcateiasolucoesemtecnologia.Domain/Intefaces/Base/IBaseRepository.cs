namespace alcateiasolucoesemtecnologia.Domain.Intefaces.Base
{
    public interface IBaseRepository<TEntity> where TEntity : class
    {
        Task Cadastrar(TEntity entity);
        Task<long> CadastrarComRetorno(TEntity entity);
        Task Atualizar(TEntity entity); 
        Task Excluir(int Id);
        Task<IEnumerable<TEntity>> BuscarPorTexto(string texto);
        Task<TEntity> Filtros(TEntity entity);
        Task<IEnumerable<TEntity>> BuscarTodos();
        Task<TEntity> BuscarPorId(string Id);
        Task<TEntity> BuscarPorId(object Id);
        Task SaveChangesAsync();
        
    }
}
