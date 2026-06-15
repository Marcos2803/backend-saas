

using fourfit.Domain.Entities;
using fourfit.Domain.Intefaces.Base;

namespace fourfit.Domain.Intefaces
{
    public interface IEnderecoEstabelecimentoRepository:IBaseRepository<EnderecoEstabelecimentos>
    {
        Task<int>CadastrarRetornoId(EnderecoEstabelecimentos model);
    }
}
