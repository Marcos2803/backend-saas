using fourfit.Core.TurmasAula.Contracts;

namespace fourfit.Core.Contratos.Contracts
{
    public sealed class AlunoMeuContratoDto
    {
        public long? ContratoAlunoId { get; init; }
        public long? PlanoAlunoId { get; init; }
        public long? PlanoId { get; init; }
        public string? PlanoNome { get; init; }
        public string? PlanoDescricao { get; init; }
        public string StatusContrato { get; init; } = string.Empty;
        public string CodigoStatusContrato { get; init; } = string.Empty;
        public string TipoCobranca { get; init; } = string.Empty;
        public DateTime? DataInicioVigencia { get; init; }
        public DateTime? DataFimVigencia { get; init; }
        public decimal ValorPlano { get; init; }
        public decimal ValorMatricula { get; init; }
        public decimal Desconto { get; init; }
        public bool AcessoLivre { get; init; }
        public int LimiteAulasSemana { get; init; }
        public int EmpresaId { get; init; }
        public int EstabelecimentoId { get; init; }
        public string FonteContrato { get; init; } = "ContratoAluno";
    }

    public sealed class AlunoMinhaMensalidadeDto
    {
        public long MensalidadeContratoId { get; init; }
        public long ContratoAlunoId { get; init; }
        public int SequenciaCompetencia { get; init; }
        public DateTime Competencia { get; init; }
        public DateTime DataVencimento { get; init; }
        public decimal ValorOriginal { get; init; }
        public decimal ValorLiquido { get; init; }
        public decimal ValorRecebido { get; init; }
        public decimal ValorAberto { get; init; }
        public string StatusMensalidade { get; init; } = string.Empty;
        public long? ContaReceberId { get; init; }
        public IReadOnlyCollection<AlunoPagamentoMensalidadeDto> Pagamentos { get; init; } =
            Array.Empty<AlunoPagamentoMensalidadeDto>();
    }

    public sealed class AlunoPagamentoMensalidadeDto
    {
        public long PagamentoMensalidadeId { get; init; }
        public long? RecebimentoId { get; init; }
        public string MetodoPagamento { get; init; } = string.Empty;
        public string StatusPagamento { get; init; } = string.Empty;
        public decimal ValorLiquidoRecebido { get; init; }
        public DateTime DataPagamento { get; init; }
    }

    public sealed class AlunoMinhaElegibilidadeDto
    {
        public bool Permitido { get; init; }
        public string Status { get; init; } = string.Empty;
        public string? Codigo { get; init; }
        public string Mensagem { get; init; } = string.Empty;
        public string FonteOficialElegibilidade { get; init; } = "AlunoElegibilidadeService";
        public long ClienteAcademiaId { get; init; }
        public long? ContratoAlunoId { get; init; }
        public long? PlanoAlunoId { get; init; }
        public string? PlanoNome { get; init; }
        public string? StatusContrato { get; init; }
        public DateTime? DataInicioVigencia { get; init; }
        public DateTime? DataFimVigencia { get; init; }
        public bool PossuiPendenciaFinanceira { get; init; }
        public long? MensalidadeContratoBloqueanteId { get; init; }
        public DateTime? DataVencimentoFinanceiro { get; init; }
        public decimal? ValorAbertoFinanceiro { get; init; }
        public string ContratoOperacionalFonte { get; init; } = string.Empty;
        public string FinanceiroOperacionalFonte { get; init; } = string.Empty;
        public bool AcessoLivre { get; init; }
        public int LimiteAulasSemana { get; init; }
        public int? UsosSemanaAtual { get; init; }
        public DateTime? InicioSemanaReferencia { get; init; }
        public DateTime? FimSemanaReferencia { get; init; }
        public IReadOnlyCollection<AlunoMotivoBloqueioAppDto> MotivosBloqueio { get; init; } =
            Array.Empty<AlunoMotivoBloqueioAppDto>();
    }

    public sealed class AlunoMotivoBloqueioAppDto
    {
        public MotivoBloqueioOperacional Motivo { get; init; }
        public string Codigo { get; init; } = string.Empty;
        public string Titulo { get; init; } = string.Empty;
        public string Mensagem { get; init; } = string.Empty;
        public string Severidade { get; init; } = string.Empty;
        public bool Bloqueante { get; init; }
    }
}
