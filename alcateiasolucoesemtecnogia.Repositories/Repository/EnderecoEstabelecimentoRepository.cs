using alcateiasolucoesemtecnoliga.Infra.Data.Contexto;
using alcateiasolucoesemtecnologia.Domain.Entities;
using alcateiasolucoesemtecnologia.Domain.Intefaces;
using alcateiasolucoesemtecnologia.Repositories.Repository.Base;

namespace alcateiasolucoesemtecnologia.Repositories.Repository
{
    public class EnderecoEstabelecimentoRepository : BaseRepository<EnderecoEstabelecimentos>, IEnderecoEstabelecimentoRepository
    {
        private readonly DataContexto _dataContexto;

        public EnderecoEstabelecimentoRepository(DataContexto dataContexto) : base(dataContexto)
        {
            _dataContexto = dataContexto;
        }

        public async Task<int> CadastrarRetornoId(EnderecoEstabelecimentos model)
        {
            await _dataContexto.Set<EnderecoEstabelecimentos>().AddAsync(model);
            await SaveChangesAsync();

            var idProperty = typeof(EnderecoEstabelecimentos).GetProperty("Id");
            if (idProperty == null)
                throw new InvalidOperationException("A entidade não possui uma propriedade 'Id'.");

            return (int)idProperty.GetValue(model);
        }
    }
}
