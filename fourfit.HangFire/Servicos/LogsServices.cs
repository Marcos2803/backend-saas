
using fourfit.Domain.Entities;
using fourfit.HangFire.Interfaces;
using fourfit.Infra.Data.Contexto;

namespace fourfit.HangFire.Servicos
{
    public class LogsServices : ILogsServices
    {
        private readonly DataContexto _dataContexto;

        public LogsServices(DataContexto dataContexto)
        {
            _dataContexto = dataContexto;
        }
        public async Task RegistrarLogs(LogsError logs)
        {
            await _dataContexto.Set<LogsError>().AddAsync(logs);
            await _dataContexto.SaveChangesAsync();
        }
    }
}
