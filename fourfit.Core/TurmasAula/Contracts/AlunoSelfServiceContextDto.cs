using fourfit.Core.Auth.Operational;
using fourfit.Domain.Auth.Session;
using fourfit.Domain.Entities;

namespace fourfit.Core.TurmasAula.Contracts
{
    public sealed class AlunoSelfServiceContextDto
    {
        public CurrentSessionContext Session { get; init; } = new();
        public OperationalContextSnapshotDto OperationalContext { get; init; } = new();
        public ClientesAcademia ClienteAcademia { get; init; } = new();
    }
}
