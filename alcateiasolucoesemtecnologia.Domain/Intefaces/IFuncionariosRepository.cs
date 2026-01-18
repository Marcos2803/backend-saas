using alcateiasolucoesemtecnologia.Domain.Entities;
using alcateiasolucoesemtecnologia.Domain.Intefaces.Base;

namespace alcateiasolucoesemtecnologia.Domain.Intefaces
{
    public interface IFuncionariosRepository:IBaseRepository<Funcionarios>
    {
        Task<IEnumerable<Funcionarios>> BuscarFuncionarios();
    }
}
