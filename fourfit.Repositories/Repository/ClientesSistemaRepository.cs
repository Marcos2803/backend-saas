
using fourfit.Domain.Entities;
using fourfit.Domain.Intefaces;
using fourfit.Infra.Data.Contexto;
using fourfit.Repositories.Repository.Base;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace fourfit.Repositories.Repository
{
    public class ClientesSistemaRepository : BaseRepository<ClientesSistema>, IClientesSistemaRepository
    {
        private readonly DataContexto _dataContexto;

        public ClientesSistemaRepository(DataContexto dataContexto) : base(dataContexto)
        {
            _dataContexto = dataContexto;
        }

        public Task<IEnumerable<ClientesSistema>> BuscarPorFiltros()
        {
            throw new NotImplementedException();
        }

        public async Task<ClientesSistema?> BuscarPorEmpresaAsync(string? cnpj, string? email)
        {
            var normalizedCnpj = NormalizeDocument(cnpj);
            var normalizedEmail = email?.Trim().ToUpper();

            return await _dataContexto.ClientesSistemas
                .FirstOrDefaultAsync(x =>
                    (!string.IsNullOrWhiteSpace(normalizedCnpj)
                        && x.Cnpj != null
                        && x.Cnpj.Replace(".", "").Replace("/", "").Replace("-", "").Trim() == normalizedCnpj) ||
                    (!string.IsNullOrWhiteSpace(normalizedEmail)
                        && x.Email != null
                        && x.Email.Trim().ToUpper() == normalizedEmail));
        }

        public async Task<IEnumerable<ClientesSistema>> GetAll()
        {
            try
            {
                var resultado = await _dataContexto.Set<ClientesSistema>()
                                       .Include(x=>x.ClienteSistemaUsuarios)
                                       .ThenInclude(csu=>csu.Usuarios)
                                       .ToListAsync();
                if (resultado.Any() || resultado!=null)
                {
                    return resultado;
                }
                return null;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private static string NormalizeDocument(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return string.Empty;

            return new string(value.Where(char.IsDigit).ToArray());
        }
    }
}
