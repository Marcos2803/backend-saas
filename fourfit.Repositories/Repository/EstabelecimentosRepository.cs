using fourfit.Domain.Entities;
using fourfit.Domain.Intefaces;
using fourfit.Infra.Data.Contexto;
using fourfit.Repositories.Repository.Base;
using Microsoft.EntityFrameworkCore;

namespace fourfit.Repositories.Repository
{
    public class EstabelecimentosRepository : BaseRepository<Estabelecimentos>, IEstabelecimentosRepository
    {
        private readonly DataContexto _dataContexto;

        public EstabelecimentosRepository(DataContexto dataContexto) : base(dataContexto)
        {
            _dataContexto = dataContexto;
        }

        public async Task<Estabelecimentos?> BuscarEstabelecimentoPorIdEmpresa(int idEstabelecimento)
        {
            return await _dataContexto.Set<Estabelecimentos>()
                .FirstOrDefaultAsync(x=>x.EstabelecimentoId == idEstabelecimento);
                         
        }

        public async Task<List<Estabelecimentos>> BuscarAtivosAsync()
        {
            return await _dataContexto.Set<Estabelecimentos>()
                .AsNoTracking()
                .Include(x => x.EnderecoEstabelecimentos)
                .Where(x => x.Ativo)
                .OrderBy(x => x.NomeFantasia)
                .ToListAsync();
        }

        public async Task<List<Estabelecimentos>> BuscarAtivosPorEmpresaAsync(int empresaId)
        {
            return await _dataContexto.Set<Estabelecimentos>()
                .AsNoTracking()
                .Include(x => x.EnderecoEstabelecimentos)
                .Where(x => x.Ativo && x.EmpresaId == empresaId)
                .OrderBy(x => x.NomeFantasia)
                .ToListAsync();
        }
    }
}
