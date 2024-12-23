using alcateiasolucoesemtecnoliga.Infra.Data.Contexto;
using alcateiasolucoesemtecnologia.Domain.Entities;
using alcateirasolucoesemtecnlogia.HangFire.Interfaces;

namespace alcateirasolucoesemtecnlogia.HangFire.Servicos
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
