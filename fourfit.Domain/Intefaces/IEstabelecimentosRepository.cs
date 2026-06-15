

using fourfit.Domain.Entities;
using fourfit.Domain.Intefaces.Base;

namespace fourfit.Domain.Intefaces
{
    public interface IEstabelecimentosRepository:IBaseRepository<Estabelecimentos>
    {
        Task<Estabelecimentos?> BuscarEstabelecimentoPorIdEmpresa(int idEstabelecimento);
        Task<List<Estabelecimentos>> BuscarAtivosAsync();
        Task<List<Estabelecimentos>> BuscarAtivosPorEmpresaAsync(int empresaId);
    }
}
