using alcateiasolucoesemtecnoliga.Infra.Data.Contexto;
using alcateiasolucoesemtecnologia.Domain.Entities;
using alcateiasolucoesemtecnologia.Domain.Intefaces;
using alcateiasolucoesemtecnologia.Repositories.Repository.Base;
using Microsoft.EntityFrameworkCore;

namespace alcateiasolucoesemtecnologia.Repositories.Repository
{
    public class EstabelecimentosRepository : BaseRepository<Estabelecimentos>, IEstabelecimentosRepository
    {
        private readonly DataContexto _dataContexto;

        public EstabelecimentosRepository(DataContexto dataContexto) : base(dataContexto)
        {
            _dataContexto = dataContexto;
        }

        public async Task<Estabelecimentos?> BuscarEstabelecimentoPorIdEmpresa(int idEstabelecimento)
        {
            return await _dataContexto.Set<Estabelecimentos>()
                .FirstOrDefaultAsync(x=>x.EstabelecimentoId == idEstabelecimento);
                         
        }
    }
}
