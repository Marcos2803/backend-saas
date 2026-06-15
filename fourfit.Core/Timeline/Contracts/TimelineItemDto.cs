namespace fourfit.Core.Timeline.Contracts
{
    public sealed class TimelineItemDto
    {
        public string Id { get; init; } = string.Empty;
        public string Tipo { get; init; } = string.Empty;
        public string Origem { get; init; } = string.Empty;
        public string OrigemId { get; init; } = string.Empty;
        public int EmpresaId { get; init; }
        public int EstabelecimentoId { get; init; }
        public string Titulo { get; init; } = string.Empty;
        public string Subtitulo { get; init; } = string.Empty;
        public string Conteudo { get; init; } = string.Empty;
        public string Categoria { get; init; } = string.Empty;
        public string Tone { get; init; } = string.Empty;
        public string? ImagemUrl { get; init; }
        public string? LinkUrl { get; init; }
        public string AutorNome { get; init; } = string.Empty;
        public DateTime? DataEvento { get; init; }
        public DateTime DataPublicacao { get; init; }
        public int Prioridade { get; init; }
        public string AccentLabel { get; init; } = string.Empty;
        public string PosterKicker { get; init; } = string.Empty;
        public IReadOnlyCollection<string> Highlights { get; init; } = Array.Empty<string>();
        public string UnitLabel { get; init; } = string.Empty;
        public string CompanyLabel { get; init; } = string.Empty;
        public TimelineEngagementPlaceholderDto EngagementPlaceholder { get; init; } = new();
        public TimelinePayloadResumoDto PayloadResumo { get; init; } = new();
    }

    public sealed class TimelineEngagementPlaceholderDto
    {
        public string LikesLabel { get; init; } = "Curtidas em breve";
        public string CommentsLabel { get; init; } = "Comentarios em breve";
    }

    public sealed class TimelinePayloadResumoDto
    {
        public long? TurmaAulaId { get; init; }
        public long? ReservaAulaId { get; init; }
        public long? CheckinId { get; init; }
        public long? MensalidadeContratoId { get; init; }
        public long? ContratoAlunoId { get; init; }
        public string? Status { get; init; }
        public string? ModalidadeDescricao { get; init; }
        public string? CoachNome { get; init; }
        public string? HoraInicio { get; init; }
        public string? HoraFim { get; init; }
        public string? StatusMensalidade { get; init; }
        public decimal? ValorAberto { get; init; }
        public DateTime? DataVencimento { get; init; }
    }
}
