using fourfit.Domain.Entities.Generics;
using fourfit.Domain.Intefaces;
using fourfit.Infra.Data.Contexto;
using Microsoft.EntityFrameworkCore;

namespace fourfit.Repositories.Repository
{
    public class PlanosAcademiaRepository : IPlanosAcademiaRepository
    {
        private readonly DataContexto _dataContexto;

        public PlanosAcademiaRepository(DataContexto dataContexto)
        {
            _dataContexto = dataContexto;
        }

        public async Task<IEnumerable<PlanosAcademia>> BuscarTodosAsync(string? search = null)
        {
            var query = _dataContexto.PlanosAcademia.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var termo = search.Trim().ToUpper();
                query = query.Where(x =>
                    x.Nome.ToUpper().Contains(termo) ||
                    x.Descricao.ToUpper().Contains(termo));
            }

            return await query
                .AsNoTracking()
                .OrderBy(x => x.Nome)
                .ToListAsync();
        }

        public async Task<PlanosAcademia?> BuscarPorIdAsync(long id)
        {
            return await _dataContexto.PlanosAcademia.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<bool> ExisteNomeAsync(string nome, long? ignoreId = null)
        {
            var query = _dataContexto.PlanosAcademia.AsQueryable();

            if (ignoreId.HasValue)
                query = query.Where(x => x.Id != ignoreId.Value);

            var normalized = nome.Trim().ToUpper();

            return await query.AnyAsync(x => x.Nome.ToUpper() == normalized);
        }

        public async Task<bool> PossuiVinculosAsync(long id)
        {
            return await _dataContexto.PlanoAluno.AnyAsync(x => x.PlanoId == id);
        }
    }
}
