using fourfit.Domain.Entities;
using fourfit.Domain.Intefaces.Base;

namespace fourfit.Domain.Intefaces
{
    public interface IEmpresasRepository:IBaseRepository<Empresas>
    {
        Task<int> Cadastrar(Empresas empresa);
        Task<Empresas> BuscarPorUser(string UserId);
        Task<Empresas> BuscarEmpresa_Estabelecimentos(string UserId, bool isAtivoEmpresa, bool isAtivoEstabelecimento);
        Task<Empresas> BuscarEmpresa(string? razaoSocial, string? proprietarioNome);
        Task<IEnumerable<Empresas>> BuscarEmpresaVisitantes(string? razaoSocial, string? proprietarioNome);
        Task<Empresas> BuscarEmpresaPorRegiao(string cidade, string regiao);
        Task<Empresas?> BuscarEmpresaAtivaAsync(int empresaId, int? activeEstabelecimentoId, CancellationToken cancellationToken = default);
        
    }
}
