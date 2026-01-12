using alcateiasolucoesemtecnoliga.Infra.Data.Contexto;
using alcateiasolucoesemtecnologia.Domain.Entities;
using alcateiasolucoesemtecnologia.Domain.Intefaces;
using alcateiasolucoesemtecnologia.Middleware;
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
               .Include(c => c.Cargos)
               .Include(e => e.Empresas)
               .Include(es => es.Estabelecimentos)
               .Include(u => u.Usuarios)
               .ThenInclude(p => p.Profiles!)
               .ThenInclude(cl => cl.ClientesBlobs)
               .Where(f => f.EmpresaId == idEmpresa && f.EstabelecimentoId == idEstabelecimento)
               .AsNoTracking()
               .ToListAsync();
            return resultado;
        }

        public async Task<Funcionarios?> BuscarPorEstabelecimentoId(int idEmpresa)
        {
            var resultado = await _dataContexto.Set<Funcionarios>()
                          .FirstOrDefaultAsync(f => f.EmpresaId == idEmpresa);

            if (resultado == null)
            {
                throw new KeyNotFoundException($"Funcionário com ID de empresa {idEmpresa} não foi encontrado.");
            }


            return resultado;
        }

        public async Task<IEnumerable<FuncionarioServicos>> BuscarServicosPorFuncionario(int funcionarioId)
        {
            var resultado = await _dataContexto.Set<FuncionarioServicos>()
                .Include(fs => fs.Servicos)
                .Where(fs => fs.FuncionarioId == funcionarioId)
                .AsNoTracking()
                .ToListAsync();
            if (resultado == null || !resultado.Any())
            {
                throw new KeyNotFoundException($"Nenhum serviço encontrado para o funcionário com ID {funcionarioId}.");
            }

            return resultado;
        }

        public async Task CadastrarServicoFuncionario(FuncionarioServicos funcionarioServicos)
        {
            var jaExiste = await _dataContexto.Set<FuncionarioServicos>()
                .AnyAsync(fs => fs.FuncionarioId == funcionarioServicos.FuncionarioId
                             && fs.ServicoId == funcionarioServicos.ServicoId);
            if (jaExiste)
            {
                throw new RegistroDuplicadoException("Este funcionário já está vinculado a este serviço.");
            }
            await _dataContexto.Set<FuncionarioServicos>().AddAsync(funcionarioServicos);
            await _dataContexto.SaveChangesAsync();
        }
    }
}
