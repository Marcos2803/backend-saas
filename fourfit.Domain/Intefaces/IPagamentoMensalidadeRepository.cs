using fourfit.Domain.Entities.Contratos;

namespace fourfit.Domain.Intefaces
{
    public interface IPagamentoMensalidadeRepository
    {
        Task<PagamentoMensalidade?> BuscarPorIdAsync(long id);
        Task<PagamentoMensalidade?> BuscarPorRecebimentoIdAsync(long recebimentoId);
        Task<IEnumerable<PagamentoMensalidade>> BuscarPorMensalidadeAsync(long mensalidadeContratoId);
        Task<IEnumerable<PagamentoMensalidade>> BuscarPorMensalidadesAsync(IEnumerable<long> mensalidadeContratoIds);
        Task<IEnumerable<PagamentoMensalidade>> BuscarPorRecebimentosIdsAsync(IEnumerable<long> recebimentoIds);
        Task<IEnumerable<PagamentoMensalidade>> BuscarPorPeriodoAsync(long estabelecimentoId, DateTime inicio, DateTime fim);
    }
}
