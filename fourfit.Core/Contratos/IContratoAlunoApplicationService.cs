using fourfit.Core.Contratos.Contracts;
using fourfit.Domain.Entities.Contratos;

namespace fourfit.Core.Contratos
{
    public interface IContratoAlunoApplicationService
    {
        Task<ContratoAlunoCompatibilidadeResult> CriarContratoAsync(CriarContratoAlunoCompatibilidadeCommand command);
        Task AtualizarStatusViaPlanoAlunoAsync(long planoAlunoId, AtualizarStatusContratoCompatibilidadeCommand command);
        Task<ContratoAluno?> ObterContratoVigenteAsync(long clienteAcademiaId, int empresaId, int estabelecimentoId);
    }
}
