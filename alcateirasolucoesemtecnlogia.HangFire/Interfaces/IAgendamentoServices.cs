using alcateiasolucoesemtecnologia.Domain.Entities;

namespace alcateirasolucoesemtecnlogia.HangFire.Interfaces
{
    public interface IAgendamentoServices
    {
        Task<IEnumerable<Agendamentos>> BuscarAgendamentos();
    }
}
