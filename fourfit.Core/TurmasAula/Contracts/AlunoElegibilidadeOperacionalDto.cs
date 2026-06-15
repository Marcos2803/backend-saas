namespace fourfit.Core.TurmasAula.Contracts
{
    public sealed class AlunoElegibilidadeOperacionalDto
    {
        public AlunoElegibilidadeStatus Status { get; init; } = AlunoElegibilidadeStatus.Elegivel;
        public bool Permitido { get; init; }
        public string? Codigo { get; init; }
        public string Mensagem { get; init; } = string.Empty;
        public long ClienteAcademiaId { get; init; }
        public long? ContratoAlunoId { get; init; }
        public long? PlanoAlunoId { get; init; }
        public string? PlanoNome { get; init; }
        public DateTime? DataVencimento { get; init; }
        public string? StatusContratoOperacional { get; init; }
        public bool AcessoLivre { get; init; }
        public int LimiteAulasSemana { get; init; }
        public string ContratoOperacionalFonte { get; init; } = "PlanoAluno";
        public string FinanceiroOperacionalFonte { get; init; } = "NaoAplicado";
        public bool PossuiPendenciaFinanceira { get; init; }
        public long? MensalidadeContratoBloqueanteId { get; init; }
        public DateTime? DataVencimentoFinanceiro { get; init; }
        public decimal? ValorAbertoFinanceiro { get; init; }
        public int ToleranciaPendenciaFinanceiraDias { get; init; }
        public DateTime? InicioSemanaReferencia { get; init; }
        public DateTime? FimSemanaReferencia { get; init; }
        public int? UsosSemanaAtual { get; init; }
        public IReadOnlyCollection<AlunoMotivoBloqueioDto> MotivosBloqueio { get; init; } =
            Array.Empty<AlunoMotivoBloqueioDto>();
    }
}
