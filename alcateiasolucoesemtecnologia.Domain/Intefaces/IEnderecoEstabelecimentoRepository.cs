using alcateiasolucoesemtecnologia.Domain.Entities;
using alcateiasolucoesemtecnologia.Domain.Intefaces.Base;

namespace alcateiasolucoesemtecnologia.Domain.Intefaces
{
    public interface IEnderecoEstabelecimentoRepository:IBaseRepository<EnderecoEstabelecimentos>
    {
        Task<int>CadastrarRetornoId(EnderecoEstabelecimentos model);
    }
}
