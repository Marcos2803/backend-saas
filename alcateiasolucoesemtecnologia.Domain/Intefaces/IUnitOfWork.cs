using alcateiasolucoesemtecnologia.Domain.Intefaces.Base;

namespace alcateiasolucoesemtecnologia.Domain.Intefaces
{
    public interface IUnitOfWork:IDisposable
    {
        IBaseRepository<T> BaseRepository<T>() where T : class;
        IUsuariosRepository UsuariosRepository { get; }
        ILogsErrorRepository LogErrorRepository { get; }
        
        Task Save();
    }
}
