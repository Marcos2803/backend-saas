using alcateiasolucoesemtecnoliga.Infra.Data.Contexto;
using alcateiasolucoesemtecnologia.Domain.Entities;
using alcateiasolucoesemtecnologia.Domain.Intefaces;
using alcateiasolucoesemtecnologia.Repositories.Repository.Base;

namespace alcateiasolucoesemtecnologia.Repositories.Repository
{
    public class FuncionariosRepository : BaseRepository<Funcionarios>, IFuncionariosRepository
    {
        public FuncionariosRepository(DataContexto dataContexto) : base(dataContexto)
        {
        }
    }
}
