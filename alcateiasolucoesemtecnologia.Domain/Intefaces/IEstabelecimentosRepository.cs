using alcateiasolucoesemtecnologia.Domain.Entities;
using alcateiasolucoesemtecnologia.Domain.Intefaces.Base;

namespace alcateiasolucoesemtecnologia.Domain.Intefaces
{
    public interface IEstabelecimentosRepository:IBaseRepository<Estabelecimentos>
    {
        Task<Estabelecimentos?> BuscarEstabelecimentoPorIdEmpresa(int idEstabelecimento);
    }
}
