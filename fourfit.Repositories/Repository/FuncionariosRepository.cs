using fourfit.Domain.Entities;
using fourfit.Domain.Intefaces;
using fourfit.Infra.Data.Contexto;
using fourfit.Repositories.Repository.Base;
using Microsoft.EntityFrameworkCore;

namespace fourfit.Repositories.Repository
{
    public class FuncionariosRepository : BaseRepository<Funcionarios>, IFuncionariosRepository
    {
        private readonly DataContexto _dataContexto;

        public FuncionariosRepository(DataContexto dataContexto) : base(dataContexto)
        {
            _dataContexto = dataContexto;
        }

        public async Task<IEnumerable<Funcionarios?>> BuscarFuncionariosPorEmpresaEstabelecimento(
            int idEmpresa,
            int idEstabelecimento,
            bool incluirRegistrosLegadosDaEmpresa = false)
        {
            return await _dataContexto.Set<Funcionarios>()
               .Include(c => c.Cargos)
               .Include(e => e.Empresas)
               .Include(e => e.Estabelecimentos)
               .Include(u => u.Usuarios)
                    .ThenInclude(u => u.Profiles!)
                        .ThenInclude(p => p.ClientesBlobs!)
               .Where(f => f.EmpresaId == idEmpresa
                   && (
                       f.EstabelecimentoId == idEstabelecimento ||
                       (incluirRegistrosLegadosDaEmpresa && f.EstabelecimentoId <= 0)
                   )
                   && (f.Ativo == true || f.Ativo == null))
               .OrderBy(f => f.NomeFuncionario)
               .ToListAsync();
        }

        public async Task<IEnumerable<Funcionarios?>> BuscarPorNome(
            string nome,
            int idEmpresa,
            int idEstabelecimento,
            bool incluirRegistrosLegadosDaEmpresa = false)
        {
            var termo = nome.Trim().ToUpper();
            return await _dataContexto.Set<Funcionarios>()
                .Include(c => c.Cargos)
                .Include(e => e.Empresas)
                .Include(e => e.Estabelecimentos)
                .Where(f => f.EmpresaId == idEmpresa
                    && (
                        f.EstabelecimentoId == idEstabelecimento ||
                        (incluirRegistrosLegadosDaEmpresa && f.EstabelecimentoId <= 0)
                    )
                    && (f.Ativo == true || f.Ativo == null)
                    && f.NomeFuncionario != null
                    && f.NomeFuncionario.ToUpper().Contains(termo))
                .OrderBy(f => f.NomeFuncionario)
                .ToListAsync();
        }

        public async Task<IEnumerable<Funcionarios>> BuscarAtivosPorUsuarioAsync(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return Array.Empty<Funcionarios>();

            return await _dataContexto.Set<Funcionarios>()
                .AsNoTracking()
                .Where(f =>
                    f.UserId == userId &&
                    f.EmpresaId > 0 &&
                    f.EstabelecimentoId > 0 &&
                    (f.Ativo == true || f.Ativo == null))
                .ToListAsync();
        }

        public async Task<Funcionarios?> BuscarPorEstabelecimentoId(int idEmpresa)
        {
            var response = await _dataContexto.Set<Funcionarios>()
                          .FirstOrDefaultAsync(f => f.EmpresaId == idEmpresa);

            if (response == null)
            {
                throw new KeyNotFoundException($"Funcionário com ID de empresa {idEmpresa} não foi encontrado.");
            }

            return response;
        }

        public async Task<Funcionarios?> BuscarPorIdAsync(int id)
        {
            return await _dataContexto.Set<Funcionarios>()
                .Include(c => c.Cargos)
                .Include(e => e.Empresas)
                .Include(e => e.Estabelecimentos)
                .FirstOrDefaultAsync(f => f.Id == id);
        }

        public async Task<bool> ExisteCpfOuEmailAsync(string cpfCnpj, string email, int empresaId, int? ignoreFuncionarioId = null)
        {
            return await _dataContexto.Set<Funcionarios>()
                .AnyAsync(f => f.EmpresaId == empresaId
                    && (f.Cpf_Cnpj == cpfCnpj || f.Email == email)
                    && (!ignoreFuncionarioId.HasValue || f.Id != ignoreFuncionarioId.Value));
        }

        public async Task CadastrarServicoFuncionario(FuncionarioServicos servicos)
        {
            await _dataContexto.Set<FuncionarioServicos>().AddAsync(servicos);
            await _dataContexto.SaveChangesAsync();
        }

        public async Task<IEnumerable<FuncionarioServicos>> BuscarServicosPorFuncionario(int funcionarioId)
        {
            return await _dataContexto.Set<FuncionarioServicos>()
                .Include(fs => fs.Servicos)
                .Where(fs => fs.FuncionarioId == funcionarioId)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
