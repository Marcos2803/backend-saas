using fourfit.Domain.Enumerables;

namespace fourfit.Domain.Entities.Contratos
{
    public class MensalidadeContrato
    {
        public long Id { get; set; }
        public long ContratoAlunoId { get; set; }
        public ContratoAluno ContratoAluno { get; set; }
        public int EmpresaId { get; set; }
        public int EstabelecimentoId { get; set; }
        public long ClienteAcademiaId { get; set; }
        public int SequenciaCompetencia { get; set; }
        public StatusMensalidadeContratoEnum StatusMensalidade { get; set; }
        public decimal ValorPlano { get; set; }
        public decimal ValorMatricula { get; set; }
        public decimal ValorBruto { get; set; }
        public decimal ValorDescontoBase { get; set; }
        public decimal ValorDesconto { get; set; }
        public decimal ValorJuros { get; set; }
        public decimal ValorMulta { get; set; }
        public decimal ValorLiquido { get; set; }
        public decimal ValorAberto { get; set; }
        public DateTime DataCompetencia { get; set; }
        public DateTime DataVencimento { get; set; }
        public DateTime DataEmissao { get; set; }
        public DateTime? DataCancelamento { get; set; }
        public long? ContaReceberId { get; set; }
        public string? ReferenciaExterna { get; set; }
        public string? Observacao { get; set; }
        public DateTime CriadoEm { get; set; }
        public DateTime? AtualizadoEm { get; set; }
        public ICollection<PagamentoMensalidade>? Pagamentos { get; set; }

        public void AtualizarDados(
            long contratoAlunoId,
            int empresaId,
            int estabelecimentoId,
            long clienteAcademiaId,
            int sequenciaCompetencia,
            decimal valorPlano,
            decimal valorMatricula,
            decimal valorDescontoBase,
            DateTime dataCompetencia,
            DateTime dataVencimento,
            DateTime dataEmissao,
            string? observacao)
        {
            ContratoAlunoId = contratoAlunoId;
            EmpresaId = empresaId;
            EstabelecimentoId = estabelecimentoId;
            ClienteAcademiaId = clienteAcademiaId;
            SequenciaCompetencia = sequenciaCompetencia;
            ValorPlano = valorPlano;
            ValorMatricula = valorMatricula;
            ValorBruto = valorPlano + valorMatricula;
            ValorDescontoBase = valorDescontoBase;
            DataCompetencia = dataCompetencia;
            DataVencimento = dataVencimento;
            DataEmissao = dataEmissao;
            Observacao = observacao;
            AtualizadoEm = DateTime.Now;

            RecalcularSaldos(Enumerable.Empty<PagamentoMensalidade>());
        }

        public void VincularContaReceber(long contaReceberId, string? referenciaExterna = null)
        {
            ContaReceberId = contaReceberId;
            ReferenciaExterna = string.IsNullOrWhiteSpace(referenciaExterna)
                ? ReferenciaExterna
                : referenciaExterna.Trim();
            AtualizadoEm = DateTime.Now;
        }

        public void AtualizarStatus(StatusMensalidadeContratoEnum status)
        {
            StatusMensalidade = status;
            AtualizadoEm = DateTime.Now;

            if (status == StatusMensalidadeContratoEnum.Cancelada)
            {
                DataCancelamento ??= DateTime.Now;
                return;
            }

            if (status != StatusMensalidadeContratoEnum.Estornada)
            {
                DataCancelamento = null;
            }
        }

        public void RecalcularSaldos(IEnumerable<PagamentoMensalidade> pagamentosConfirmados)
        {
            var pagamentos = pagamentosConfirmados
                .Where(x => x.StatusPagamento == StatusPagamentoMensalidadeEnum.Confirmado)
                .ToArray();

            ValorDesconto = ValorDescontoBase + pagamentos.Sum(x => x.ValorDescontoAplicado);
            ValorJuros = pagamentos.Sum(x => x.ValorJurosAplicado);
            ValorMulta = pagamentos.Sum(x => x.ValorMultaAplicada);
            ValorLiquido = Math.Max(0, ValorBruto - ValorDesconto + ValorJuros + ValorMulta);

            var totalRecebido = pagamentos.Sum(x => x.ValorLiquidoRecebido);
            ValorAberto = Math.Max(0, ValorLiquido - totalRecebido);
            AtualizadoEm = DateTime.Now;

            if (StatusMensalidade == StatusMensalidadeContratoEnum.Cancelada ||
                StatusMensalidade == StatusMensalidadeContratoEnum.Estornada)
            {
                return;
            }

            if (ValorAberto <= 0)
            {
                StatusMensalidade = StatusMensalidadeContratoEnum.Recebida;
                return;
            }

            StatusMensalidade = totalRecebido > 0
                ? StatusMensalidadeContratoEnum.Parcial
                : StatusMensalidadeContratoEnum.Aberta;
        }
    }
}
