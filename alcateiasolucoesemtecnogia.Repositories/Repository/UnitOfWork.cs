using alcateiasolucoesemtecnoliga.Infra.Data.Contexto;
using alcateiasolucoesemtecnologia.Domain.Entities;
using alcateiasolucoesemtecnologia.Domain.Entities.Account;
using alcateiasolucoesemtecnologia.Domain.Intefaces;
using alcateiasolucoesemtecnologia.Domain.Intefaces.Base;
using alcateiasolucoesemtecnologia.Domain.Jwt;
using alcateiasolucoesemtecnologia.Repositories.Repository.Base;
using alcateiasolucoesemtecnologia.Repositories.Repository.Jwt;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;

namespace alcateiasolucoesemtecnologia.Repositories.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly DataContexto _dataContexto;
        private readonly UserManager<Usuarios> _userManager;
        private readonly SignInManager<Usuarios> _signInManager;
        private readonly IConfiguration _config;
        private readonly RoleManager<IdentityRole> _roleManager;
        private bool _disposed = false;
        private IUsuariosRepository _usuariosRepository;
        private ILogsErrorRepository _logsErrorRepository;
        private IGenerateJwtTokenrRepository _generateJwtTokenRepository;
        private IUserManagerRepository _userManagerRepository;
        private IValidatedEmailRepository _validatedEmailRepository;
        private IClientesBarbeariaRepository _clientesBarbeariaRepository;
        private IClientesSistemaRepository _clientesSistemaRepository;
        private IAgendamentosRepository _agendamentosRepository;
        private IUsuariosTipoServicosRepository _usuariosTipoServicosRepository;
        private IProfilesRepository _profilesRepository;
        private IEmpresasRepository _empresaRepository;
        private IEstabelecimentosRepository _estabelecimentosRepository;
        private IEnderecoEstabelecimentoRepository _enderecoEstabelecimento;
        private IFuncionariosRepository _funcionariosRepository;
        private ITipoUsuarioRepository _tipoUsuarioRepository;
        private ITipoUsuarioContratoRepository _tipoUsuarioContratoRepository;
        public UnitOfWork(
            DataContexto dataContexto,
            UserManager<Usuarios> userManager,
            SignInManager<Usuarios> signInManager,
            IConfiguration config, RoleManager<IdentityRole> roleManager)
        {
            _dataContexto = dataContexto;
            _userManager = userManager;
            _signInManager = signInManager;
            _config = config;
            _roleManager = roleManager;
        }
        public IUsuariosRepository UsuariosRepository => _usuariosRepository ??= new UsuariosRepository(_userManager, _signInManager);

        public ILogsErrorRepository LogErrorRepository => _logsErrorRepository ??= new LogsErrorRepository(_dataContexto);

        public IGenerateJwtTokenrRepository GenerateJwtTokenrRepository => _generateJwtTokenRepository ??= new GeneratorJwtTokenRepository(_config, this);

        public IUserManagerRepository UserManagerRepository => _userManagerRepository ??= new UserManagerRepository(_roleManager, _userManager);

        public IValidatedEmailRepository ValidatedEmailRepository => _validatedEmailRepository ??= new ValidateEmailRepository(_dataContexto);

        public IClientesBarbeariaRepository ClientesBarbeariaRepository => _clientesBarbeariaRepository ??= new ClientesBarbeariaRepository(_dataContexto);

        public IClientesSistemaRepository ClientesSistemaRepository => _clientesSistemaRepository ??= new ClientesSistemaRepository(_dataContexto);

        public IAgendamentosRepository AgendamentosRepository => _agendamentosRepository ??= new AgendamentosRepository(_dataContexto);

        public IUsuariosTipoServicosRepository UsuariosTipoServicosRepository => _usuariosTipoServicosRepository ??= new UsuarioTipoServicosRepository(_dataContexto);

        public IProfilesRepository ProfilesRepository => _profilesRepository ??= new ProfilesRepository(_dataContexto);

        public IEmpresasRepository EmpresasRepository => _empresaRepository ??= new EmpresasRepository(_dataContexto);

        public IEstabelecimentosRepository EstabelecimentosRepository => _estabelecimentosRepository ??= new EstabelecimentosRepository(_dataContexto);

        public IEnderecoEstabelecimentoRepository EnderecoEstabelecimentoRepository => _enderecoEstabelecimento ??= new EnderecoEstabelecimentoRepository(_dataContexto);

        public IFuncionariosRepository FuncionariosRepository => _funcionariosRepository ??= new FuncionariosRepository(_dataContexto);

        public ITipoUsuarioContratoRepository TipoUsuarioContratoRepository => _tipoUsuarioContratoRepository??=new TipoUsuarioContratoRepository(_dataContexto);

        public ITipoUsuarioRepository TipoUsuarioRepository => _tipoUsuarioRepository ??=new TipoUsuarioRepository(_dataContexto);
        

        public IBaseRepository<T> BaseRepository<T>() where T : class
        {
            return new BaseRepository<T>(_dataContexto);
        }


        protected virtual void Dispose(bool disposing)
        {

            if (!_disposed)
            {
                if (disposing)
                {
                    _dataContexto.Dispose();
                }
            }
            _disposed = true;

        }
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        public async Task Save()
        {
            await _dataContexto.SaveChangesAsync();
        }

        public async Task<int> CommitAsync()
        {
            return await _dataContexto.SaveChangesAsync();
        }

        public async Task<IDbContextTransaction> BeginTransactionAsync()
        {
            return await _dataContexto.Database.BeginTransactionAsync();
        }
    }
}
