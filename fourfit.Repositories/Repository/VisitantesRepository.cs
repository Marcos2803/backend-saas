using fourfit.Domain.Entities;
using fourfit.Domain.Enumerables;
using fourfit.Domain.Intefaces;
using fourfit.Infra.Data.Contexto;
using fourfit.Repositories.Repository.Base;
using Microsoft.EntityFrameworkCore;

namespace fourfit.Repositories.Repository
{
    public class VisitantesRepository : BaseRepository<Visitante>, IVisitantesRepository
    {
        private readonly DataContexto _dataContexto;

        public VisitantesRepository(DataContexto dataContexto) : base(dataContexto)
        {
            _dataContexto = dataContexto;
        }

        public async Task<IEnumerable<Visitante>> BuscarTodosAsync(
            int empresaId,
            int estabelecimentoId,
            string? search = null,
            VisitanteStatusEnum? status = null)
        {
            var query = BaseQuery()
                .Where(x => x.EmpresaId == empresaId && x.EstabelecimentoId == estabelecimentoId);

            if (status.HasValue)
                query = query.Where(x => x.Status == status.Value);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var termo = search.Trim().ToUpperInvariant();
                var telefoneBusca = NormalizeDigits(search);

                query = query.Where(x =>
                    x.Nome.ToUpper().Contains(termo) ||
                    x.Origem.ToUpper().Contains(termo) ||
                    (x.Email != null && x.Email.ToUpper().Contains(termo)) ||
                    (!string.IsNullOrWhiteSpace(telefoneBusca) && x.TelefoneNormalizado.Contains(telefoneBusca)) ||
                    (!string.IsNullOrWhiteSpace(telefoneBusca) &&
                     x.DocumentoNormalizado != null &&
                     x.DocumentoNormalizado.Contains(telefoneBusca)));
            }

            return await query
                .OrderByDescending(x => x.DataCriacao)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Visitante?> BuscarPorIdAsync(long id)
        {
            return await BaseQuery()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<IEnumerable<Visitante>> BuscarDuplicidadesAsync(
            int empresaId,
            string telefoneNormalizado,
            string? emailNormalizado,
            string? documentoNormalizado,
            long? ignoreId = null)
        {
            var query = BaseQuery()
                .Where(x => x.EmpresaId == empresaId);

            if (ignoreId.HasValue)
                query = query.Where(x => x.Id != ignoreId.Value);

            return await query
                .Where(x =>
                    (!string.IsNullOrWhiteSpace(telefoneNormalizado) &&
                     x.TelefoneNormalizado == telefoneNormalizado) ||
                    (!string.IsNullOrWhiteSpace(emailNormalizado) &&
                     x.EmailNormalizado != null &&
                     x.EmailNormalizado == emailNormalizado) ||
                    (!string.IsNullOrWhiteSpace(documentoNormalizado) &&
                     x.DocumentoNormalizado != null &&
                     x.DocumentoNormalizado == documentoNormalizado))
                .OrderByDescending(x => x.DataCriacao)
                .AsNoTracking()
                .ToListAsync();
        }

        private IQueryable<Visitante> BaseQuery()
        {
            return _dataContexto.Set<Visitante>()
                .Include(x => x.Empresa)
                .Include(x => x.Estabelecimento)
                .Include(x => x.ResponsavelComercial)
                .Include(x => x.ClienteAcademia)
                .Include(x => x.PlanoAluno);
        }

        private static string NormalizeDigits(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return string.Empty;

            return new string(value.Where(char.IsDigit).ToArray());
        }
    }
}
