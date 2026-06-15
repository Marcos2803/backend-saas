using fourfit.Core.TurmasAula.Contracts;

namespace fourfit.Core.TurmasAula
{
    public interface IAlunoSelfServiceContextService
    {
        Task<AlunoSelfServiceContextDto> ResolveAsync(
            string requiredScope,
            CancellationToken cancellationToken = default);
    }
}
