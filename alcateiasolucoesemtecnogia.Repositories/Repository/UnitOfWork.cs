using alcateiasolucoesemtecnoliga.Infra.Data.Contexto;
using alcateiasolucoesemtecnologia.Domain.Entities.Account;
using alcateiasolucoesemtecnologia.Domain.Intefaces;
using alcateiasolucoesemtecnologia.Domain.Intefaces.Base;
using alcateiasolucoesemtecnologia.Domain.Jwt;
using alcateiasolucoesemtecnologia.Repositories.Repository.Base;
using alcateiasolucoesemtecnologia.Repositories.Repository.Jwt;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;

namespace alcateiasolucoesemtecnologia.Repositories.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly DataContexto _dataContexto;
        private readonly UserManager<Usuarios> _userManager;
        private readonly SignInManager<Usuarios> _signInManager;
        private readonly IConfiguration _config;
        private bool _disposed = false;
        private IUsuariosRepository _usuariosRepository;
        private ILogsErrorRepository _logsErrorRepository;
        private IGenerateJwtTokenrRepository _generateJwtTokenRepository;
        public UnitOfWork(DataContexto dataContexto, 
            UserManager<Usuarios> userManager,
            SignInManager<Usuarios> signInManager,
            IConfiguration config)
        {
            _dataContexto = dataContexto;
            _userManager = userManager;
            _signInManager = signInManager;
            _config = config;
        }
        public IUsuariosRepository UsuariosRepository => _usuariosRepository ??= new UsuariosRepository(_userManager, _signInManager,_dataContexto);

        public ILogsErrorRepository LogErrorRepository => _logsErrorRepository ??= new LogsErrorRepository(_dataContexto);

        public IGenerateJwtTokenrRepository GenerateJwtTokenrRepository => _generateJwtTokenRepository ??= new GeneratorJwtTokenRepository(_config, this);

        public IBaseRepository<T> BaseRepository<T>() where T : class
        {
            return new BaseRepository<T>(_dataContexto);
        }

        
        protected virtual void Dispose(bool disposing) {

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
    }
}
