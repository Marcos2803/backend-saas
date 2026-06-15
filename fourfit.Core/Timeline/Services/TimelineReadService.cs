using System.Globalization;
using System.Text;
using fourfit.Core.Contratos;
using fourfit.Core.Timeline.Contracts;
using fourfit.Core.TurmasAula;
using fourfit.Core.TurmasAula.Contracts;
using fourfit.Domain.Entities;
using fourfit.Domain.Entities.Contratos;
using fourfit.Domain.Enumerables;
using fourfit.Domain.Intefaces;
using Microsoft.Extensions.Logging;

namespace fourfit.Core.Timeline.Services
{
    public sealed class TimelineReadService : ITimelineReadService
    {
        private const int DefaultLimit = 20;
        private const int MaxLimit = 40;
        private const int FeedLimitCap = 20;
        private const int ReservationWindowDays = 30;
        private const int CheckinWindowDays = 45;
        private const int FinanceDueSoonWindowDays = 5;
        private static readonly CultureInfo PtBrCulture = new("pt-BR");

        private readonly IUnitOfWork _unitOfWork;
        private readonly IAlunoSelfServiceContextService _alunoSelfServiceContextService;
        private readonly IAlunoElegibilidadeService _alunoElegibilidadeService;
        private readonly IContratoAlunoApplicationService _contratoAlunoApplicationService;
        private readonly ILogger<TimelineReadService> _logger;

        public TimelineReadService(
            IUnitOfWork unitOfWork,
            IAlunoSelfServiceContextService alunoSelfServiceContextService,
            IAlunoElegibilidadeService alunoElegibilidadeService,
            IContratoAlunoApplicationService contratoAlunoApplicationService,
            ILogger<TimelineReadService> logger)
        {
            _unitOfWork = unitOfWork;
            _alunoSelfServiceContextService = alunoSelfServiceContextService;
            _alunoElegibilidadeService = alunoElegibilidadeService;
            _contratoAlunoApplicationService = contratoAlunoApplicationService;
            _logger = logger;
        }

        public async Task<IReadOnlyCollection<TimelineItemDto>> ListarAlunoHomeAsync(
            int limit = 20,
            CancellationToken cancellationToken = default)
        {
            var normalizedLimit = limit <= 0 ? DefaultLimit : Math.Min(limit, MaxLimit);
            var context = await _alunoSelfServiceContextService.ResolveAsync(
                "unit.read",
                cancellationToken);

            var operationalContext = context.OperationalContext;
            var companyLabel = ResolveCompanyLabel(context);
            var unitLabel = ResolveUnitLabel(context);

            var editorialItems = await _unitOfWork.FeedInstitucionalRepository.BuscarAtivosPorContextoAsync(
                operationalContext.ActiveEmpresaId,
                operationalContext.ActiveEstabelecimentoId,
                Math.Min(normalizedLimit, FeedLimitCap));

            var reservationItems = await _unitOfWork.ReservaAulaRepository.BuscarRecentesPorClienteNoContextoAsync(
                context.ClienteAcademia.Id,
                operationalContext.ActiveEstabelecimentoId,
                Math.Min(normalizedLimit, 10));

            var checkinItems = await _unitOfWork.CheckinRepository.BuscarRecentesPorClienteNoContextoAsync(
                context.ClienteAcademia.Id,
                operationalContext.ActiveEstabelecimentoId,
                Math.Min(normalizedLimit, 10));

            var elegibilidade = await _alunoElegibilidadeService.AvaliarAsync(
                context.ClienteAcademia.Id,
                operationalContext,
                AlunoOperacaoTipo.ReservaAula,
                cancellationToken);

            var items = new List<TimelineItemDto>(normalizedLimit + 8);
            items.AddRange(editorialItems.Select(x => MapEditorialItem(x, unitLabel, companyLabel)));
            items.AddRange(MapReservationItems(
                reservationItems,
                operationalContext.ActiveEmpresaId,
                unitLabel,
                companyLabel));
            items.AddRange(MapCheckinItems(
                checkinItems,
                operationalContext.ActiveEmpresaId,
                unitLabel,
                companyLabel));

            var financialSignal = await BuildFinancialSignalAsync(
                context,
                elegibilidade,
                companyLabel,
                unitLabel);

            if (financialSignal != null)
            {
                items.Add(financialSignal);
            }

            var ordered = items
                .OrderByDescending(x => x.Prioridade)
                .ThenByDescending(x => x.DataPublicacao)
                .ThenByDescending(x => x.DataEvento ?? DateTime.MinValue)
                .Take(normalizedLimit)
                .ToArray();

            _logger.LogInformation(
                "Timeline AlunoHome composta. ClienteAcademiaId={ClienteAcademiaId} EmpresaId={EmpresaId} EstabelecimentoId={EstabelecimentoId} Total={Total} Editorial={Editorial} Reservas={Reservas} Checkins={Checkins} Financeiro={Financeiro} Limit={Limit}",
                context.ClienteAcademia.Id,
                operationalContext.ActiveEmpresaId,
                operationalContext.ActiveEstabelecimentoId,
                ordered.Length,
                items.Count(x => string.Equals(x.Origem, "FeedInstitucionalItem", StringComparison.Ordinal)),
                items.Count(x => string.Equals(x.Origem, "ReservaAula", StringComparison.Ordinal)),
                items.Count(x => string.Equals(x.Origem, "Checkin", StringComparison.Ordinal)),
                items.Count(x => string.Equals(x.Origem, "MensalidadeContrato", StringComparison.Ordinal)),
                normalizedLimit);

            return ordered;
        }

        private async Task<TimelineItemDto?> BuildFinancialSignalAsync(
            AlunoSelfServiceContextDto context,
            AlunoElegibilidadeOperacionalDto elegibilidade,
            string companyLabel,
            string unitLabel)
        {
            MensalidadeContrato? mensalidade = null;
            var today = DateTime.Today;

            if (elegibilidade.MensalidadeContratoBloqueanteId.HasValue)
            {
                mensalidade = await _unitOfWork.MensalidadeContratoRepository.BuscarPorIdAsync(
                    elegibilidade.MensalidadeContratoBloqueanteId.Value);
            }

            if (mensalidade == null)
            {
                var contratoAtual = await _contratoAlunoApplicationService.ObterContratoVigenteAsync(
                    context.ClienteAcademia.Id,
                    context.OperationalContext.ActiveEmpresaId,
                    context.OperationalContext.ActiveEstabelecimentoId);

                if (contratoAtual != null)
                {
                    mensalidade = (await _unitOfWork.MensalidadeContratoRepository.BuscarPorContratoAsync(contratoAtual.Id))
                        .Where(x =>
                            x.StatusMensalidade != StatusMensalidadeContratoEnum.Cancelada &&
                            x.StatusMensalidade != StatusMensalidadeContratoEnum.Estornada &&
                            x.StatusMensalidade != StatusMensalidadeContratoEnum.Recebida &&
                            x.ValorAberto > 0 &&
                            x.DataVencimento.Date >= today &&
                            x.DataVencimento.Date <= today.AddDays(FinanceDueSoonWindowDays))
                        .OrderBy(x => x.DataVencimento)
                        .ThenBy(x => x.SequenciaCompetencia)
                        .FirstOrDefault();
                }
            }

            if (mensalidade == null)
            {
                return null;
            }

            var isBlocking = elegibilidade.MensalidadeContratoBloqueanteId == mensalidade.Id ||
                mensalidade.DataVencimento.Date < today;
            var tipo = isBlocking ? "FinanceiroPendente" : "FinanceiroVencimentoProximo";
            var categoria = "Comunicado";
            var dataVencimento = mensalidade.DataVencimento;
            var diasParaVencimento = (dataVencimento.Date - today).Days;
            var prioridade = isBlocking
                ? 100
                : Math.Max(84, 90 - Math.Max(diasParaVencimento, 0));

            var titulo = isBlocking
                ? "Pendencia financeira na unidade ativa"
                : "Vencimento proximo da sua mensalidade";

            var subtitulo = $"Vencimento em {FormatDate(dataVencimento)}";
            var conteudo = isBlocking
                ? $"Existe um valor em aberto de {FormatCurrency(mensalidade.ValorAberto)} vinculado ao seu contrato operacional atual."
                : $"Sua mensalidade atual vence em {FormatDate(dataVencimento)} com saldo aberto de {FormatCurrency(mensalidade.ValorAberto)}.";

            var highlights = new[]
            {
                $"Status: {mensalidade.StatusMensalidade}",
                $"Valor aberto: {FormatCurrency(mensalidade.ValorAberto)}",
                $"Vencimento: {FormatDate(dataVencimento)}"
            };

            return CreateTimelineItem(
                id: $"mensalidade:{mensalidade.Id}",
                tipo: tipo,
                origem: "MensalidadeContrato",
                origemId: mensalidade.Id.ToString(CultureInfo.InvariantCulture),
                empresaId: mensalidade.EmpresaId,
                estabelecimentoId: mensalidade.EstabelecimentoId,
                titulo: titulo,
                subtitulo: subtitulo,
                conteudo: conteudo,
                categoria: categoria,
                tone: ResolveTone(categoria),
                imagemUrl: null,
                linkUrl: null,
                autorNome: unitLabel,
                dataEvento: dataVencimento,
                dataPublicacao: dataVencimento,
                prioridade: prioridade,
                accentLabel: BuildAccentLabel(unitLabel),
                posterKicker: isBlocking ? "ATENCAO" : "VENCIMENTO",
                highlights: highlights,
                unitLabel: unitLabel,
                companyLabel: companyLabel,
                payloadResumo: new TimelinePayloadResumoDto
                {
                    MensalidadeContratoId = mensalidade.Id,
                    ContratoAlunoId = mensalidade.ContratoAlunoId,
                    Status = tipo,
                    StatusMensalidade = mensalidade.StatusMensalidade.ToString(),
                    ValorAberto = mensalidade.ValorAberto,
                    DataVencimento = mensalidade.DataVencimento
                });
        }

        private static IEnumerable<TimelineItemDto> MapReservationItems(
            IReadOnlyCollection<ReservaAula> reservations,
            int empresaId,
            string unitLabel,
            string companyLabel)
        {
            var minAulaDate = DateTime.Today.AddDays(-1);

            return reservations
                .Where(x =>
                    x.TurmaAula != null &&
                    x.TurmaAula.DataAula >= minAulaDate &&
                    (string.Equals(x.Status, "Reservada", StringComparison.OrdinalIgnoreCase) ||
                     string.Equals(x.Status, "ListaEspera", StringComparison.OrdinalIgnoreCase)) &&
                    x.DataReserva >= DateTime.Today.AddDays(-ReservationWindowDays))
                .Select(x =>
                {
                    var turma = x.TurmaAula!;
                    var modalidade = turma.Modalidade?.Descricao ?? "Aula";
                    var tituloBase = ResolveTurmaTitle(turma, modalidade);
                    var isWaitingList = string.Equals(x.Status, "ListaEspera", StringComparison.OrdinalIgnoreCase);
                    var categoria = "Cronograma";
                    var prioridade = isWaitingList
                        ? 86
                        : Math.Max(74, 82 - Math.Max((turma.DataAula.Date - DateTime.Today).Days, 0));

                    var titulo = isWaitingList
                        ? $"Lista de espera em {tituloBase}"
                        : $"Reserva confirmada em {tituloBase}";

                    var subtitulo = BuildTurmaSubtitle(turma);
                    var conteudo = isWaitingList
                        ? $"Voce esta na lista de espera para a aula de {modalidade} na unidade ativa."
                        : $"Sua reserva foi registrada para a aula de {modalidade} na unidade ativa.";

                    var highlights = BuildOperationalHighlights(
                        turma.DataAula,
                        turma.HoraInicio,
                        turma.HoraFim,
                        modalidade,
                        turma.Funcionario?.NomeFuncionario);

                    return CreateTimelineItem(
                        id: $"reserva:{x.Id}",
                        tipo: isWaitingList ? "ReservaListaEspera" : "ReservaCriada",
                        origem: "ReservaAula",
                        origemId: x.Id.ToString(CultureInfo.InvariantCulture),
                        empresaId: empresaId,
                        estabelecimentoId: turma.EstabelecimentoId,
                        titulo: titulo,
                        subtitulo: subtitulo,
                        conteudo: conteudo,
                        categoria: categoria,
                        tone: ResolveTone(categoria),
                        imagemUrl: null,
                        linkUrl: null,
                        autorNome: turma.Funcionario?.NomeFuncionario ?? unitLabel,
                        dataEvento: CombineDateTime(turma.DataAula, turma.HoraInicio),
                        dataPublicacao: x.DataReserva,
                        prioridade: prioridade,
                        accentLabel: BuildAccentLabel(unitLabel),
                        posterKicker: isWaitingList ? "LISTA DE ESPERA" : "SUA AULA",
                        highlights: highlights,
                        unitLabel: turma.Estabelecimento?.NomeFantasia ?? unitLabel,
                        companyLabel: companyLabel,
                        payloadResumo: new TimelinePayloadResumoDto
                        {
                            TurmaAulaId = turma.Id,
                            ReservaAulaId = x.Id,
                            Status = x.Status,
                            ModalidadeDescricao = modalidade,
                            CoachNome = turma.Funcionario?.NomeFuncionario,
                            HoraInicio = FormatTime(turma.HoraInicio),
                            HoraFim = FormatTime(turma.HoraFim)
                        });
                })
                .ToArray();
        }

        private static IEnumerable<TimelineItemDto> MapCheckinItems(
            IReadOnlyCollection<Checkin> checkins,
            int empresaId,
            string unitLabel,
            string companyLabel)
        {
            var minCheckinDate = DateTime.Now.AddDays(-CheckinWindowDays);

            return checkins
                .Where(x =>
                    x.DataHoraCheckin >= minCheckinDate &&
                    string.Equals(x.Status, "Liberado", StringComparison.OrdinalIgnoreCase))
                .Select(x =>
                {
                    var modalidade = x.TurmaAula?.Modalidade?.Descricao ?? "Treino";
                    var tituloBase = ResolveTurmaTitle(x.TurmaAula, modalidade);
                    var categoria = "Cronograma";
                    var subtitulo = $"Check-in em {FormatDateTime(x.DataHoraCheckin)}";
                    var conteudo = $"Seu check-in foi registrado com sucesso em {tituloBase}.";
                    var highlights = BuildOperationalHighlights(
                        x.TurmaAula?.DataAula,
                        x.TurmaAula?.HoraInicio,
                        x.TurmaAula?.HoraFim,
                        modalidade,
                        null,
                        x.Origem);

                    return CreateTimelineItem(
                        id: $"checkin:{x.Id}",
                        tipo: "CheckinRegistrado",
                        origem: "Checkin",
                        origemId: x.Id.ToString(CultureInfo.InvariantCulture),
                        empresaId: empresaId,
                        estabelecimentoId: x.EstabelecimentoId,
                        titulo: $"Check-in registrado em {tituloBase}",
                        subtitulo: subtitulo,
                        conteudo: conteudo,
                        categoria: categoria,
                        tone: ResolveTone(categoria),
                        imagemUrl: null,
                        linkUrl: null,
                        autorNome: x.Estabelecimento?.NomeFantasia ?? unitLabel,
                        dataEvento: x.DataHoraCheckin,
                        dataPublicacao: x.DataHoraCheckin,
                        prioridade: 72,
                        accentLabel: BuildAccentLabel(unitLabel),
                        posterKicker: "CHECK-IN",
                        highlights: highlights,
                        unitLabel: x.Estabelecimento?.NomeFantasia ?? unitLabel,
                        companyLabel: companyLabel,
                        payloadResumo: new TimelinePayloadResumoDto
                        {
                            TurmaAulaId = x.TurmaAulaId,
                            ReservaAulaId = x.ReservaAulaId,
                            CheckinId = x.Id,
                            Status = x.Status,
                            ModalidadeDescricao = modalidade
                        });
                })
                .ToArray();
        }

        private static TimelineItemDto MapEditorialItem(
            FeedInstitucionalItem item,
            string fallbackUnitLabel,
            string companyLabel)
        {
            var categoria = NormalizeCategory(item.Categoria);
            var tone = ResolveTone(categoria);
            var linkUrl = ExtractFirstUrl(item.Conteudo);
            var cleanedContent = RemoveUrlFromContent(item.Conteudo, linkUrl);
            var unitLabel = item.Estabelecimento?.NomeFantasia ?? fallbackUnitLabel;
            var titulo = string.IsNullOrWhiteSpace(item.Titulo) ? "Publicacao institucional" : item.Titulo.Trim();
            var conteudo = BuildBodyText(cleanedContent, titulo);

            return CreateTimelineItem(
                id: $"feed:{item.Id}",
                tipo: "Institucional",
                origem: "FeedInstitucionalItem",
                origemId: item.Id.ToString(CultureInfo.InvariantCulture),
                empresaId: item.EmpresaId,
                estabelecimentoId: item.EstabelecimentoId,
                titulo: titulo,
                subtitulo: unitLabel,
                conteudo: conteudo,
                categoria: categoria,
                tone: tone,
                imagemUrl: string.IsNullOrWhiteSpace(item.ImagemUrl) ? null : item.ImagemUrl.Trim(),
                linkUrl: linkUrl,
                autorNome: string.IsNullOrWhiteSpace(item.AutorNome) ? "Equipe FourFit" : item.AutorNome.Trim(),
                dataEvento: null,
                dataPublicacao: item.DataPublicacao,
                prioridade: ResolveEditorialPriority(categoria),
                accentLabel: BuildAccentLabel(unitLabel),
                posterKicker: BuildPosterKicker(categoria),
                highlights: BuildHighlights(cleanedContent, titulo),
                unitLabel: unitLabel,
                companyLabel: companyLabel,
                payloadResumo: new TimelinePayloadResumoDto
                {
                    Status = "Publicado"
                });
        }

        private static TimelineItemDto CreateTimelineItem(
            string id,
            string tipo,
            string origem,
            string origemId,
            int empresaId,
            int estabelecimentoId,
            string titulo,
            string subtitulo,
            string conteudo,
            string categoria,
            string tone,
            string? imagemUrl,
            string? linkUrl,
            string autorNome,
            DateTime? dataEvento,
            DateTime dataPublicacao,
            int prioridade,
            string accentLabel,
            string posterKicker,
            IReadOnlyCollection<string> highlights,
            string unitLabel,
            string companyLabel,
            TimelinePayloadResumoDto payloadResumo)
        {
            return new TimelineItemDto
            {
                Id = id,
                Tipo = tipo,
                Origem = origem,
                OrigemId = origemId,
                EmpresaId = empresaId,
                EstabelecimentoId = estabelecimentoId,
                Titulo = titulo,
                Subtitulo = subtitulo,
                Conteudo = conteudo,
                Categoria = categoria,
                Tone = tone,
                ImagemUrl = imagemUrl,
                LinkUrl = linkUrl,
                AutorNome = autorNome,
                DataEvento = dataEvento,
                DataPublicacao = dataPublicacao,
                Prioridade = prioridade,
                AccentLabel = accentLabel,
                PosterKicker = posterKicker,
                Highlights = highlights,
                UnitLabel = unitLabel,
                CompanyLabel = companyLabel,
                EngagementPlaceholder = new TimelineEngagementPlaceholderDto(),
                PayloadResumo = payloadResumo
            };
        }

        private static string ResolveCompanyLabel(AlunoSelfServiceContextDto context)
        {
            return context.ClienteAcademia.ClientesSistema?.NomeFantasia?.Trim()
                ?? context.ClienteAcademia.Empresa?.RazaoSocial?.Trim()
                ?? "FourFit";
        }

        private static string ResolveUnitLabel(AlunoSelfServiceContextDto context)
        {
            return context.ClienteAcademia.Estabelecimento?.NomeFantasia?.Trim()
                ?? $"Unidade {context.OperationalContext.ActiveEstabelecimentoId}";
        }

        private static string NormalizeCategory(string? value)
        {
            var normalized = value?.Trim().ToLowerInvariant();
            return normalized switch
            {
                "cronograma" => "Cronograma",
                "campanha" => "Campanha",
                "comunicado" => "Comunicado",
                _ => "Comunicado"
            };
        }

        private static string ResolveTone(string categoria)
        {
            return categoria switch
            {
                "Cronograma" => "schedule",
                "Campanha" => "brand",
                _ => "community"
            };
        }

        private static int ResolveEditorialPriority(string categoria)
        {
            return categoria switch
            {
                "Cronograma" => 68,
                "Campanha" => 58,
                _ => 62
            };
        }

        private static string BuildPosterKicker(string categoria)
        {
            return categoria switch
            {
                "Cronograma" => "DA SEMANA",
                "Campanha" => "EM DESTAQUE",
                _ => "DA UNIDADE"
            };
        }

        private static string BuildAccentLabel(string value)
        {
            var normalized = value
                .Normalize(NormalizationForm.FormD)
                .Where(ch => CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
                .Select(ch => char.IsLetterOrDigit(ch) ? ch : '\0')
                .Where(ch => ch != '\0')
                .ToArray();

            var result = new string(normalized).ToUpperInvariant();
            if (string.IsNullOrWhiteSpace(result))
            {
                return "FOURFIT";
            }

            return result.Length <= 10 ? result : result[..10];
        }

        private static string? ExtractFirstUrl(string content)
        {
            if (string.IsNullOrWhiteSpace(content))
            {
                return null;
            }

            var match = System.Text.RegularExpressions.Regex.Match(
                content,
                @"https?:\/\/\S+",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase);

            return match.Success ? match.Value : null;
        }

        private static string RemoveUrlFromContent(string content, string? url)
        {
            if (string.IsNullOrWhiteSpace(content) || string.IsNullOrWhiteSpace(url))
            {
                return content?.Trim() ?? string.Empty;
            }

            return content.Replace(url, string.Empty, StringComparison.OrdinalIgnoreCase)
                .Replace("  ", " ", StringComparison.Ordinal)
                .Trim();
        }

        private static string BuildBodyText(string content, string fallbackTitle)
        {
            var trimmed = content.Trim();
            if (string.IsNullOrWhiteSpace(trimmed))
            {
                return fallbackTitle;
            }

            return trimmed.Length <= 180
                ? trimmed
                : $"{trimmed[..177].TrimEnd()}...";
        }

        private static IReadOnlyCollection<string> BuildHighlights(string content, string title)
        {
            var segments = content
                .Split(['\r', '\n', ';', '|'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Take(6)
                .ToArray();

            if (segments.Length > 0)
            {
                return segments;
            }

            return title
                .Split(['-', '|'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Take(4)
                .ToArray();
        }

        private static IReadOnlyCollection<string> BuildOperationalHighlights(
            DateTime? dataAula,
            TimeSpan? horaInicio,
            TimeSpan? horaFim,
            string? modalidade,
            string? coachNome,
            string? origem = null)
        {
            var highlights = new List<string>(5);

            if (dataAula.HasValue)
            {
                highlights.Add($"Data: {FormatDate(dataAula.Value)}");
            }

            if (horaInicio.HasValue)
            {
                var horaLabel = horaFim.HasValue
                    ? $"{FormatTime(horaInicio.Value)} - {FormatTime(horaFim.Value)}"
                    : FormatTime(horaInicio.Value);

                highlights.Add($"Horario: {horaLabel}");
            }

            if (!string.IsNullOrWhiteSpace(modalidade))
            {
                highlights.Add($"Modalidade: {modalidade}");
            }

            if (!string.IsNullOrWhiteSpace(coachNome))
            {
                highlights.Add($"Coach: {coachNome}");
            }

            if (!string.IsNullOrWhiteSpace(origem))
            {
                highlights.Add($"Origem: {origem}");
            }

            return highlights.Take(6).ToArray();
        }

        private static string ResolveTurmaTitle(TurmaAula? turma, string modalidadeFallback)
        {
            if (!string.IsNullOrWhiteSpace(turma?.Titulo))
            {
                return turma.Titulo!.Trim();
            }

            if (!string.IsNullOrWhiteSpace(turma?.Modalidade?.Descricao))
            {
                return turma.Modalidade.Descricao!.Trim();
            }

            return modalidadeFallback;
        }

        private static string BuildTurmaSubtitle(TurmaAula? turma)
        {
            if (turma == null)
            {
                return string.Empty;
            }

            var parts = new List<string>(3)
            {
                $"{FormatDate(turma.DataAula)} as {FormatTime(turma.HoraInicio)}"
            };

            if (!string.IsNullOrWhiteSpace(turma.Funcionario?.NomeFuncionario))
            {
                parts.Add(turma.Funcionario.NomeFuncionario.Trim());
            }

            if (!string.IsNullOrWhiteSpace(turma.Estabelecimento?.NomeFantasia))
            {
                parts.Add(turma.Estabelecimento.NomeFantasia.Trim());
            }

            return string.Join(" - ", parts);
        }

        private static DateTime? CombineDateTime(DateTime? date, TimeSpan? time)
        {
            if (!date.HasValue)
            {
                return null;
            }

            return date.Value.Date + (time ?? TimeSpan.Zero);
        }

        private static string FormatDate(DateTime value)
        {
            return value.ToString("dd/MM/yyyy", PtBrCulture);
        }

        private static string FormatDateTime(DateTime value)
        {
            return value.ToString("dd/MM/yyyy 'as' HH:mm", PtBrCulture);
        }

        private static string FormatTime(TimeSpan value)
        {
            return value.ToString(@"hh\:mm", PtBrCulture);
        }

        private static string FormatCurrency(decimal value)
        {
            return value.ToString("C", PtBrCulture);
        }
    }
}
