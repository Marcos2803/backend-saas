using alcateiasolucoesemtecnologia.Domain.Intefaces.Base;
using alcateiasolucoesemtecnologia.Domain.Jwt;
using Microsoft.EntityFrameworkCore.Storage;

namespace alcateiasolucoesemtecnologia.Domain.Intefaces
{
    public interface IUnitOfWork:IDisposable
    {
        IBaseRepository<T> BaseRepository<T>() where T : class;
        IUsuariosRepository UsuariosRepository { get; }
        ILogsErrorRepository LogErrorRepository { get; }
        IGenerateJwtTokenrRepository GenerateJwtTokenrRepository { get; }
        IUserManagerRepository UserManagerRepository { get; }
        IValidatedEmailRepository ValidatedEmailRepository { get; }
        IClientesBarbeariaRepository ClientesBarbeariaRepository { get; }
        IClientesSistemaRepository ClientesSistemaRepository { get; }
        IAgendamentosRepository AgendamentosRepository { get; }
        IUsuariosTipoServicosRepository UsuariosTipoServicosRepository { get; }
        IProfilesRepository ProfilesRepository { get; }
        IEmpresasRepository EmpresasRepository { get; }
        IEstabelecimentosRepository EstabelecimentosRepository { get; }
        IEnderecoEstabelecimentoRepository EnderecoEstabelecimentoRepository { get; }
        IFuncionariosRepository FuncionariosRepository { get; }
        ITipoUsuarioContratoRepository TipoUsuarioContratoRepository { get; }
        ITipoUsuarioRepository TipoUsuarioRepository { get; }
        Task Save();
        Task<IDbContextTransaction> BeginTransactionAsync();
        Task<int> CommitAsync();

    }
}
