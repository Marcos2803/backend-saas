using fourfit.Domain.Entities;
using fourfit.Domain.Intefaces;
using fourfit.Infra.Data.Contexto;
using fourfit.Repositories.Repository.Base;
using Microsoft.EntityFrameworkCore;

namespace fourfit.Repositories.Repository
{
    public class ClientesAcademiaRepository : BaseRepository<ClientesAcademia>, IClientesAcademiaRepository
    {
        private readonly DataContexto _dataContexto;

        public ClientesAcademiaRepository(DataContexto dataContexto) : base(dataContexto)
        {
            _dataContexto = dataContexto;
        }

        public async Task<IEnumerable<ClientesAcademia>> BuscarTodosAsync(
            string? search = null,
            int? empresaId = null,
            int? estabelecimentoId = null,
            bool incluirRegistrosLegadosDaEmpresa = false)
        {
            var query = _dataContexto.ClientesAcademia
                .Include(x => x.ClientesSistema)
                .Include(x => x.Empresa)
                .Include(x => x.Estabelecimento)
                .AsQueryable();

            if (empresaId.HasValue && empresaId.Value > 0)
                query = query.Where(x => x.EmpresaId == empresaId.Value);

            if (estabelecimentoId.HasValue && estabelecimentoId.Value > 0)
            {
                query = query.Where(x =>
                    x.EstabelecimentoId == estabelecimentoId.Value ||
                    (incluirRegistrosLegadosDaEmpresa && x.EstabelecimentoId <= 0));
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var termo = search.Trim().ToUpper();
                query = query.Where(x =>
                    (x.NomeCliente != null && x.NomeCliente.ToUpper().Contains(termo)) ||
                    (x.Email != null && x.Email.ToUpper().Contains(termo)) ||
                    (x.Contato != null && x.Contato.ToUpper().Contains(termo)));
            }

            return await query
                .OrderBy(x => x.NomeCliente)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<ClientesAcademia?> BuscarPorIdAsync(long id)
        {
            return await _dataContexto.ClientesAcademia
                .Include(x => x.ClientesSistema)
                .Include(x => x.Empresa)
                .Include(x => x.Estabelecimento)
                .Include(x => x.Usuarios)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<ClientesAcademia?> BuscarPorUserIdAsync(string userId)
        {
            return await _dataContexto.ClientesAcademia
                .Include(x => x.ClientesSistema)
                .Include(x => x.Empresa)
                .Include(x => x.Estabelecimento)
                .Include(x => x.Usuarios)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.UserId == userId);
        }

        public async Task<IReadOnlyCollection<ClientesAcademia>> BuscarTodosPorUsuarioOuEmailAsync(string? userId, string? email)
        {
            var query = _dataContexto.ClientesAcademia
                .Include(x => x.ClientesSistema)
                .Include(x => x.Empresa)
                .Include(x => x.Estabelecimento)
                .Include(x => x.Usuarios)
                .AsQueryable();

            var hasUserId = !string.IsNullOrWhiteSpace(userId);
            var hasEmail = !string.IsNullOrWhiteSpace(email);

            if (!hasUserId && !hasEmail)
            {
                return Array.Empty<ClientesAcademia>();
            }

            if (hasUserId && hasEmail)
            {
                var normalizedEmail = email!.Trim().ToUpper();
                query = query.Where(x =>
                    x.UserId == userId ||
                    (x.Email != null && x.Email.ToUpper() == normalizedEmail) ||
                    (x.Usuarios != null && x.Usuarios.Email != null &&
                     x.Usuarios.Email.ToUpper() == normalizedEmail));
            }
            else if (hasUserId)
            {
                query = query.Where(x => x.UserId == userId);
            }
            else
            {
                var normalizedEmail = email!.Trim().ToUpper();
                query = query.Where(x =>
                    (x.Email != null && x.Email.ToUpper() == normalizedEmail) ||
                    (x.Usuarios != null && x.Usuarios.Email != null &&
                     x.Usuarios.Email.ToUpper() == normalizedEmail));
            }

            var clientes = await query
                .AsNoTracking()
                .ToListAsync();

            return clientes
                .GroupBy(x => x.Id)
                .Select(group => group.First())
                .OrderByDescending(x => hasUserId && string.Equals(x.UserId, userId, StringComparison.OrdinalIgnoreCase))
                .ThenBy(x => x.EmpresaId)
                .ThenBy(x => x.EstabelecimentoId)
                .ThenByDescending(x => x.DataCadastro)
                .ToArray();
        }

        public async Task<ClientesAcademia?> BuscarPorUsuarioOuEmailNoContextoAsync(
            string? userId,
            string? email,
            int empresaId,
            int estabelecimentoId)
        {
            if (empresaId <= 0 || estabelecimentoId <= 0)
            {
                return null;
            }

            var clientes = await BuscarTodosPorUsuarioOuEmailAsync(userId, email);

            return clientes.FirstOrDefault(x =>
                x.EmpresaId == empresaId &&
                x.EstabelecimentoId == estabelecimentoId);
        }

        public async Task<ClientesAcademia?> BuscarPorUsuarioOuEmailAsync(string? userId, string? email)
        {
            var clientes = await BuscarTodosPorUsuarioOuEmailAsync(userId, email);
            return clientes.FirstOrDefault();
        }

        public async Task<IEnumerable<ClientesAcademia>> BuscarDuplicidadesAsync(
            int empresaId,
            string? contatoNormalizado,
            string? emailNormalizado)
        {
            var query = _dataContexto.ClientesAcademia
                .Include(x => x.Estabelecimento)
                .Where(x => x.EmpresaId == empresaId);

            if (!string.IsNullOrWhiteSpace(emailNormalizado))
            {
                query = query.Where(x =>
                    (x.Email != null && x.Email.Trim().ToUpper() == emailNormalizado) ||
                    x.Contato != null);
            }
            else if (!string.IsNullOrWhiteSpace(contatoNormalizado))
            {
                query = query.Where(x => x.Contato != null);
            }

            var candidatos = await query
                .OrderByDescending(x => x.DataCadastro)
                .AsNoTracking()
                .ToListAsync();

            return candidatos.Where(x =>
                (!string.IsNullOrWhiteSpace(contatoNormalizado) &&
                 !string.IsNullOrWhiteSpace(x.Contato) &&
                 NormalizeDigits(x.Contato) == contatoNormalizado) ||
                (!string.IsNullOrWhiteSpace(emailNormalizado) &&
                 !string.IsNullOrWhiteSpace(x.Email) &&
                 x.Email.Trim().ToUpper() == emailNormalizado));
        }

        public async Task<bool> ExisteClienteAcademiaAsync(
            string? email,
            string? contato,
            int empresaId,
            int estabelecimentoId,
            long? ignoreId = null)
        {
            var query = _dataContexto.ClientesAcademia.Where(
                x => x.EmpresaId == empresaId && x.EstabelecimentoId == estabelecimentoId);

            if (ignoreId.HasValue)
                query = query.Where(x => x.Id != ignoreId.Value);

            return await query.AnyAsync(x =>
                (!string.IsNullOrWhiteSpace(email) && x.Email == email) ||
                (!string.IsNullOrWhiteSpace(contato) && x.Contato == contato));
        }

        public async Task<bool> PossuiAgendamentosAsync(long id)
        {
            return await _dataContexto.Agendamentos.AnyAsync(x => x.ClienteAcademiaId == id);
        }

        public async Task<bool> ExisteVinculoUsuarioAsync(string userId, long? ignoreId = null)
        {
            var query = _dataContexto.ClientesAcademia.Where(x => x.UserId == userId);

            if (ignoreId.HasValue)
                query = query.Where(x => x.Id != ignoreId.Value);

            return await query.AnyAsync();
        }

        private static string NormalizeDigits(string value)
        {
            return new string(value.Where(char.IsDigit).ToArray());
        }
    }
}
