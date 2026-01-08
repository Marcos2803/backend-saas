using alcateiasolucoesemtecnoliga.Infra.Data.Contexto;
using alcateiasolucoesemtecnologia.Domain.Entities;
using alcateiasolucoesemtecnologia.Domain.Intefaces;
using alcateiasolucoesemtecnologia.Repositories.Repository.Base;
using Microsoft.EntityFrameworkCore;

namespace alcateiasolucoesemtecnologia.Repositories.Repository
{
    public class FuncionariosRepository : BaseRepository<Funcionarios>, IFuncionariosRepository
    {
        private readonly DataContexto _dataContexto;

        public FuncionariosRepository(DataContexto dataContexto) : base(dataContexto)
        {
           _dataContexto = dataContexto;
        }

        public async Task<IEnumerable<Funcionarios?>> BuscarFuncionariosPorEmpresaEstabelecimento(int idEmpresa, int idEstabelecimento)
        {
             var resultado = await _dataContexto.Set<Funcionarios>()
                .Include(c=> c.Cargos)
                .Include(e=> e.Empresas)
                .Include(es=> es.Estabelecimentos)
                .Where(f => f.EmpresaId == idEmpresa && f.EstabelecimentoId == idEstabelecimento)
                .ToListAsync();
            return resultado;
        }

        public async Task<Funcionarios?> BuscarPorEstabelecimentoId(int idEmpresa)
        {
            var resultado = await _dataContexto.Set<Funcionarios>()
                          .FirstOrDefaultAsync(f => f.EmpresaId == idEmpresa);

            return resultado;
        }
    }
}
