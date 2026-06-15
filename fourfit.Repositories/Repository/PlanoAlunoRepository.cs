using fourfit.Domain.Entities;
using fourfit.Domain.Enumerables;
using fourfit.Domain.Intefaces;
using fourfit.Infra.Data.Contexto;
using Microsoft.EntityFrameworkCore;

namespace fourfit.Repositories.Repository
{
    public class PlanoAlunoRepository : IPlanoAlunoRepository
    {
        private readonly DataContexto _dataContexto;

        public PlanoAlunoRepository(DataContexto dataContexto)
        {
            _dataContexto = dataContexto;
        }

        public async Task<IEnumerable<PlanoAluno>> BuscarPorClienteAsync(long clienteId)
        {
            return await _dataContexto.PlanoAluno
                .Include(x => x.PlanosAcademia)
                .Include(x => x.AlunoAcademia)
                .Where(x => x.AlunoAcademiaId == clienteId)
                .OrderByDescending(x => x.DataInicio)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<PlanoAluno?> BuscarPlanoAtualPorClienteAsync(long clienteId)
        {
            return await _dataContexto.PlanoAluno
                .Include(x => x.PlanosAcademia)
                .Include(x => x.AlunoAcademia)
                .Where(x =>
                    x.AlunoAcademiaId == clienteId &&
                    x.StatusPlano == StatusPlanoEnum.Ativo)
                .OrderByDescending(x => x.DataInicio)
                .AsNoTracking()
                .FirstOrDefaultAsync();
        }

        public async Task<PlanoAluno?> BuscarPlanoAtualPorUsuarioAsync(string? userId, string? email)
        {
            var query = _dataContexto.PlanoAluno
                .Include(x => x.PlanosAcademia)
                .Include(x => x.AlunoAcademia)
                    .ThenInclude(x => x.Usuarios)
                .Where(x => x.StatusPlano == StatusPlanoEnum.Ativo)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(userId))
            {
                var planoPorUsuario = await query
                    .Where(x => x.AlunoAcademia.UserId == userId)
                    .OrderByDescending(x => x.DataInicio)
                    .AsNoTracking()
                    .FirstOrDefaultAsync();

                if (planoPorUsuario != null)
                    return planoPorUsuario;
            }

            if (string.IsNullOrWhiteSpace(email))
                return null;

            var normalizedEmail = email.Trim().ToUpper();

            return await query
                .Where(x =>
                    (x.AlunoAcademia.Email != null &&
                     x.AlunoAcademia.Email.ToUpper() == normalizedEmail) ||
                    (x.AlunoAcademia.Usuarios != null &&
                     x.AlunoAcademia.Usuarios.Email != null &&
                     x.AlunoAcademia.Usuarios.Email.ToUpper() == normalizedEmail))
                .OrderByDescending(x => x.DataInicio)
                .AsNoTracking()
                .FirstOrDefaultAsync();
        }

        public async Task<PlanoAluno?> BuscarPorIdAsync(long id)
        {
            return await _dataContexto.PlanoAluno
                .Include(x => x.PlanosAcademia)
                .Include(x => x.AlunoAcademia)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<IEnumerable<PlanoAluno>> BuscarPlanosAtivosPorClienteAsync(long clienteId, long? ignoreId = null)
        {
            var query = _dataContexto.PlanoAluno
                .Include(x => x.PlanosAcademia)
                .Include(x => x.AlunoAcademia)
                .Where(x =>
                    x.AlunoAcademiaId == clienteId &&
                    x.StatusPlano == StatusPlanoEnum.Ativo);

            if (ignoreId.HasValue)
                query = query.Where(x => x.Id != ignoreId.Value);

            return await query.ToListAsync();
        }
    }
}
