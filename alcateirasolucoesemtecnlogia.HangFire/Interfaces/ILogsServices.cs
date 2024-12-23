using alcateiasolucoesemtecnologia.Domain.Entities;

namespace alcateirasolucoesemtecnlogia.HangFire.Interfaces
{
    public interface ILogsServices
    {
        Task RegistrarLogs(LogsError logs);
    }
}
