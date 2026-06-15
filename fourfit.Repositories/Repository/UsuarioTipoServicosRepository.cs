using fourfit.Domain.Entities.Account;
using fourfit.Domain.Intefaces;
using fourfit.Infra.Data.Contexto;
using fourfit.Repositories.Repository.Base;
using Microsoft.EntityFrameworkCore;

namespace fourfit.Repositories.Repository
{
    public class UsuarioTipoServicosRepository : BaseRepository<Usuarios>, IUsuariosTipoServicosRepository
    {
        private readonly DataContexto _dataContexto;

        public UsuarioTipoServicosRepository(DataContexto dataContexto) : base(dataContexto)
        {
            _dataContexto = dataContexto;
        }

        public async Task<IEnumerable<Usuarios>> BuscarUsuarios()
        {
            try
            {
                var result = await _dataContexto.Set<Usuarios>()
                    .Include(t => t.TipoConta)
                    .Include(g => g.Generos)
                    .Where(x => x.isDeletado == false)
                    .ToListAsync();

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao buscar usuários: {ex.Message}", ex);
            }
        }

        public async Task<IEnumerable<Usuarios>> BuscarUsuariosPorStatus(int status)
        {
            try
            {
                var result = await _dataContexto.Set<Usuarios>()
                    .Where(X => X.EmailConfirmed == Convert.ToBoolean(status)
                    && X.isDeletado == false)
                    .Include(t => t.TipoConta)
                    .Include(g => g.Generos)
                    .ToListAsync();

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao buscar usuários: {ex.Message}", ex);
            }
        }

        public async Task<IEnumerable<Usuarios>> BuscarUsuariosPorNome(
            string nome,
            int? empresaId = null,
            int? estabelecimentoId = null)
        {
            var termo = nome.Trim().ToUpper();

            var query = _dataContexto.Set<Usuarios>()
                .Include(x => x.Funcionarios)
                .Include(x => x.ClientesAcademia)
                .Where(x => !x.isDeletado &&
                    ((x.PrimeiroNome != null && x.PrimeiroNome.ToUpper().Contains(termo)) ||
                     (x.UltimoNome != null && x.UltimoNome.ToUpper().Contains(termo)) ||
                     (x.Email != null && x.Email.ToUpper().Contains(termo))));

            if (empresaId.HasValue && empresaId.Value > 0)
            {
                query = query.Where(x =>
                    x.EmpresaId == empresaId.Value ||
                    (x.Funcionarios != null && x.Funcionarios.EmpresaId == empresaId.Value) ||
                    (x.ClientesAcademia != null && x.ClientesAcademia.EmpresaId == empresaId.Value));
            }

            if (estabelecimentoId.HasValue && estabelecimentoId.Value > 0)
            {
                query = query.Where(x =>
                    x.EstabelecimentoId == estabelecimentoId.Value ||
                    (x.Funcionarios != null && x.Funcionarios.EstabelecimentoId == estabelecimentoId.Value) ||
                    (x.ClientesAcademia != null && x.ClientesAcademia.EstabelecimentoId == estabelecimentoId.Value));
            }

            return await query
                .OrderBy(x => x.PrimeiroNome)
                .ThenBy(x => x.UltimoNome)
                .Take(20)
                .ToListAsync();
        }
    }
}
