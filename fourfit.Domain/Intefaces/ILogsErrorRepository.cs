

using fourfit.Domain.Entities;

namespace fourfit.Domain.Intefaces
{
    public interface ILogsErrorRepository
    {
        Task Register(LogsError logs);
        Task<IEnumerable<LogsError>> GetLogs();
    }
}
