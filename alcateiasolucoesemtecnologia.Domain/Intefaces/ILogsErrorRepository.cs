using alcateiasolucoesemtecnologia.Domain.Entities;

namespace alcateiasolucoesemtecnologia.Domain.Intefaces
{
    public interface ILogsErrorRepository
    {
        Task Register(LogsError logs);
        Task<IEnumerable<LogsError>> GetLogs();
    }
}
