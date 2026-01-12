using alcateiasolucoesemtecnologia.Domain.Entities;
using alcateiasolucoesemtecnologia.Domain.Intefaces.Base;

namespace alcateiasolucoesemtecnologia.Domain.Intefaces
{
    public interface IFuncionariosRepository:IBaseRepository<Funcionarios>
    {
        Task<IEnumerable<Funcionarios?>> BuscarFuncionariosPorEmpresaEstabelecimento(int idEmpresa, int idEstabelecimento);
        Task<Funcionarios?> BuscarPorEstabelecimentoId(int idEmpresa);
        Task CadastrarServicoFuncionario(FuncionarioServicos funcionarioServicos);
        Task<IEnumerable<FuncionarioServicos>> BuscarServicosPorFuncionario(int funcionarioId);
    }
}
