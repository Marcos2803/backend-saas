
using fourfit.Domain.Entities;
using fourfit.Domain.Intefaces;
using fourfit.Infra.Data.Contexto;
using fourfit.Repositories.Repository.Base;

namespace fourfit.Repositories.Repository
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
