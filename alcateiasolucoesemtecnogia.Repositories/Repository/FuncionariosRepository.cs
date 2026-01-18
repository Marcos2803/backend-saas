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

        public async Task<IEnumerable<Funcionarios>> BuscarFuncionarios()
          { 
            return await _dataContexto.Funcionarios
                .AsNoTracking()
                .Where(x => x.Ativo == true)
                .OrderBy(f => f.NomeFuncionario)
                .ToListAsync(); 
        }
    }
}
