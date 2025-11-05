using alcateiasolucoesemtecnologia.Domain.Entities;
using alcateiasolucoesemtecnologia.Domain.Intefaces.Base;

namespace alcateiasolucoesemtecnologia.Domain.Intefaces
{
    public interface IEmpresasRepository:IBaseRepository<Empresas>
    {
        Task<int> Cadastrar(Empresas empresa);
        Task<Empresas> BuscarPorUser(string UserId);
    }
}
