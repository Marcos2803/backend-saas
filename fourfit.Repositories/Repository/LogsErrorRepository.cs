
using fourfit.Domain.Entities;
using fourfit.Domain.Intefaces;
using fourfit.Domain.LogsErros;
using fourfit.Infra.Data.Contexto;


namespace fourfit.Repositories.Repository
{
    public class LogsErrorRepository : ILogsErrorRepository
    {
        private readonly DataContexto _dataContexto;
        private readonly ErrorLogger<DataContexto> _errorLogger;

        public LogsErrorRepository(DataContexto dataContexto)
        {
            _dataContexto = dataContexto;
           // _errorLogger = errorLogger;
        }
        public async Task<IEnumerable<LogsError>> GetLogs()
        {
            throw new NotImplementedException();
        }

        public async Task Register(LogsError logs)
        {
             //_errorLogger.LogError(logs.Message);
            await _dataContexto.Set<LogsError>().AddAsync(logs);
            await _dataContexto.SaveChangesAsync();
        }
    }
}
