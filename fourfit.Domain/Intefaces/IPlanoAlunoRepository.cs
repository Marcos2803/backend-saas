using fourfit.Domain.Entities;

namespace fourfit.Domain.Intefaces
{
    public interface IPlanoAlunoRepository
    {
        Task<IEnumerable<PlanoAluno>> BuscarPorClienteAsync(long clienteId);
        Task<PlanoAluno?> BuscarPlanoAtualPorClienteAsync(long clienteId);
        Task<PlanoAluno?> BuscarPlanoAtualPorUsuarioAsync(string? userId, string? email);
        Task<PlanoAluno?> BuscarPorIdAsync(long id);
        Task<IEnumerable<PlanoAluno>> BuscarPlanosAtivosPorClienteAsync(long clienteId, long? ignoreId = null);
    }
}
