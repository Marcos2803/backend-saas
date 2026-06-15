using fourfit.Domain.Entities;

namespace fourfit.Domain.Intefaces
{
    public interface IFuncionariosRepository
    {
        Task<IEnumerable<Funcionarios?>> BuscarFuncionariosPorEmpresaEstabelecimento(
            int idEmpresa,
            int idEstabelecimento,
            bool incluirRegistrosLegadosDaEmpresa = false);
        Task<IEnumerable<Funcionarios?>> BuscarPorNome(
            string nome,
            int idEmpresa,
            int idEstabelecimento,
            bool incluirRegistrosLegadosDaEmpresa = false);
        Task<IEnumerable<Funcionarios>> BuscarAtivosPorUsuarioAsync(string userId);
        Task<Funcionarios?> BuscarPorEstabelecimentoId(int idEmpresa);
        Task<Funcionarios?> BuscarPorIdAsync(int id);
        Task<bool> ExisteCpfOuEmailAsync(string cpfCnpj, string email, int empresaId, int? ignoreFuncionarioId = null);
        Task Cadastrar(Funcionarios funcionario);
        Task Atualizar(Funcionarios funcionario);
        Task CadastrarServicoFuncionario(FuncionarioServicos servicos);
        Task<IEnumerable<FuncionarioServicos>> BuscarServicosPorFuncionario(int funcionarioId);
    }
}
