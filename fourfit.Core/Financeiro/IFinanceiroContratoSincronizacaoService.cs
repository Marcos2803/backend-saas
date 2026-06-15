using fourfit.Core.Financeiro.Contracts;
using fourfit.Domain.Entities.Contratos;
using fourfit.Domain.Entities.Financeiro;

namespace fourfit.Core.Financeiro
{
    public interface IFinanceiroContratoSincronizacaoService
    {
        Task<MensalidadeContrato?> SincronizarContaReceberAdesaoAsync(
            GerarContaReceberAdesaoCommand command,
            ContaReceber contaReceber);

        Task<PagamentoMensalidade?> SincronizarRecebimentoAsync(
            ContaReceber contaReceber,
            Recebimento recebimento);

        Task CancelarMensalidadePorContaReceberAsync(long contaReceberId, string? observacao);
    }
}
