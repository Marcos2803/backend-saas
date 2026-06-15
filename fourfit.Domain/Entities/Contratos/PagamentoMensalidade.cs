using fourfit.Domain.Enumerables;

namespace fourfit.Domain.Entities.Contratos
{
    public class PagamentoMensalidade
    {
        public long Id { get; set; }
        public long MensalidadeContratoId { get; set; }
        public MensalidadeContrato MensalidadeContrato { get; set; }
        public MetodoPagamentoEnum MetodoPagamento { get; set; }
        public StatusPagamentoMensalidadeEnum StatusPagamento { get; set; }
        public decimal ValorRecebido { get; set; }
        public decimal ValorDescontoAplicado { get; set; }
        public decimal ValorJurosAplicado { get; set; }
        public decimal ValorMultaAplicada { get; set; }
        public decimal ValorLiquidoRecebido { get; set; }
        public DateTime DataPagamento { get; set; }
        public long? RecebimentoId { get; set; }
        public string? ComprovanteReferencia { get; set; }
        public string? Observacao { get; set; }
        public DateTime CriadoEm { get; set; }

        public void AtualizarDados(
            long mensalidadeContratoId,
            MetodoPagamentoEnum metodoPagamento,
            decimal valorRecebido,
            decimal valorDescontoAplicado,
            decimal valorJurosAplicado,
            decimal valorMultaAplicada,
            DateTime dataPagamento,
            long? recebimentoId,
            string? comprovanteReferencia,
            string? observacao)
        {
            MensalidadeContratoId = mensalidadeContratoId;
            MetodoPagamento = metodoPagamento;
            StatusPagamento = StatusPagamentoMensalidadeEnum.Confirmado;
            ValorRecebido = valorRecebido;
            ValorDescontoAplicado = valorDescontoAplicado;
            ValorJurosAplicado = valorJurosAplicado;
            ValorMultaAplicada = valorMultaAplicada;
            ValorLiquidoRecebido = valorRecebido - valorDescontoAplicado + valorJurosAplicado + valorMultaAplicada;
            DataPagamento = dataPagamento;
            RecebimentoId = recebimentoId;
            ComprovanteReferencia = comprovanteReferencia;
            Observacao = observacao;
        }
    }
}
