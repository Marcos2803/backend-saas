

using fourfit.Domain.Entities;

namespace fourfit.HangFire.Interfaces
{
    public interface ILogsServices
    {
        Task RegistrarLogs(LogsError logs);
    }
}
