using System.Text.Json;
using fourfit.Core.Auth.Contracts;
using fourfit.Core.Auth.Operational;
using fourfit.Core.Partners.Contracts;
using fourfit.Core.TurmasAula;
using fourfit.Core.TurmasAula.Contracts;
using fourfit.Domain.Auth.Session;
using fourfit.Domain.Entities;
using fourfit.Domain.Entities.Partners;
using fourfit.Domain.Enumerables;
using fourfit.Domain.Intefaces;

namespace fourfit.Core.Partners.Services
{
    public sealed class PartnerOperationalDecisionService : IPartnerOperationalDecisionService
    {
        private static readonly string[] PartnerReservationScopes =
        {
            "unit.read",
            "unit.turmas.read",
            "unit.reservas.read",
            "unit.reservas.write"
        };

        private static readonly string[] PartnerCheckinScopes =
        {
            "unit.read",
            "unit.turmas.read",
            "unit.reservas.read",
            "unit.reservas.write",
            "unit.checkin.read",
            "unit.checkin.write"
        };

        private readonly IUnitOfWork _unitOfWork;
        private readonly IAlunoElegibilidadeService _alunoElegibilidadeService;
        private readonly IReservaElegibilidadeService _reservaElegibilidadeService;
        private readonly ICheckinElegibilidadeService _checkinElegibilidadeService;

        public PartnerOperationalDecisionService(
            IUnitOfWork unitOfWork,
            IAlunoElegibilidadeService alunoElegibilidadeService,
            IReservaElegibilidadeService reservaElegibilidadeService,
            ICheckinElegibilidadeService checkinElegibilidadeService)
        {
            _unitOfWork = unitOfWork;
            _alunoElegibilidadeService = alunoElegibilidadeService;
            _reservaElegibilidadeService = reservaElegibilidadeService;
            _checkinElegibilidadeService = checkinElegibilidadeService;
        }

        public async Task<PartnerOperationDecisionResultDto> ProcessTotalPassReservationAsync(
            PartnerIntegrationConfig config,
            TurmaAula turma,
            PartnerReservationInboundDto inboundReservation,
            PartnerWebhookLog webhookLog,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(config);
            ArgumentNullException.ThrowIfNull(turma);
            ArgumentNullException.ThrowIfNull(inboundReservation);
            ArgumentNullException.ThrowIfNull(webhookLog);

            var operationType = ResolveOperationType(inboundReservation.Status);
            OperationLogDraft? baseLog = null;

            if (!config.Enabled)
            {
                return await RegistrarResultadoAsync(
                    BuildBaseLog(config, webhookLog, inboundReservation, operationType, null, null, null)
                        .WithDecision(
                            PartnerOperationDecisionType.IgnoredConfiguration,
                            "PARTNER_CONFIG_DISABLED",
                            "A configuracao do parceiro esta desabilitada para esta unidade."),
                    permitido: null,
                    mutated: false);
            }

            if (RequiresReservationSync(operationType) && !config.SyncReservations)
            {
                return await RegistrarResultadoAsync(
                    BuildBaseLog(config, webhookLog, inboundReservation, operationType, null, null, null)
                        .WithDecision(
                            PartnerOperationDecisionType.IgnoredConfiguration,
                            "PARTNER_SYNC_RESERVATIONS_DISABLED",
                            "A sincronizacao de reservas esta desabilitada para esta configuracao."),
                    permitido: null,
                    mutated: false);
            }

            if (operationType == PartnerOperationType.Checkin && !config.SyncCheckins)
            {
                return await RegistrarResultadoAsync(
                    BuildBaseLog(config, webhookLog, inboundReservation, operationType, null, null, null)
                        .WithDecision(
                            PartnerOperationDecisionType.IgnoredConfiguration,
                            "PARTNER_SYNC_CHECKINS_DISABLED",
                            "A sincronizacao de check-ins esta desabilitada para esta configuracao."),
                    permitido: null,
                    mutated: false);
            }

            try
            {
                if (!string.IsNullOrWhiteSpace(inboundReservation.ExternalCheckinId) &&
                    operationType == PartnerOperationType.Checkin)
                {
                    var existingCheckinMapping =
                        await _unitOfWork.PartnerCheckinMappingRepository.BuscarPorExternalCheckinAsync(
                            inboundReservation.ExternalCheckinId,
                            inboundReservation.Provider);

                    if (existingCheckinMapping != null)
                    {
                        return await RegistrarResultadoAsync(
                            BuildBaseLog(
                                    config,
                                    webhookLog,
                                    inboundReservation,
                                    operationType,
                                    null,
                                    null,
                                    null)
                                .WithInternals(null, turma.Id, null, existingCheckinMapping.CheckinId)
                                .WithDecision(
                                    PartnerOperationDecisionType.IgnoredIdempotent,
                                    "PARTNER_CHECKIN_IDEMPOTENTE",
                                    "O check-in externo ja foi sincronizado anteriormente."),
                            permitido: null,
                            mutated: false);
                    }
                }

                var reservationMapping =
                    await _unitOfWork.PartnerReservationMappingRepository.BuscarPorExternalReservationAsync(
                        inboundReservation.ExternalReservationId,
                        inboundReservation.Provider);

                ReservaAula? existingReservation = null;
                if (reservationMapping != null)
                {
                    existingReservation =
                        await _unitOfWork.ReservaAulaRepository.BuscarPorIdAsync(
                            reservationMapping.ReservaAulaId);

                    if (existingReservation == null)
                    {
                        throw new InvalidOperationException(
                            "O mapping de reserva externa existe, mas a reserva interna nao foi encontrada.");
                    }
                }

                if (operationType is PartnerOperationType.ReservationCancellation or PartnerOperationType.ReservationNoShow)
                {
                    return await ProcessCancellationAsync(
                        config,
                        turma,
                        inboundReservation,
                        webhookLog,
                        reservationMapping,
                        existingReservation);
                }

                var resolvedMember = await ResolveMemberAsync(
                    inboundReservation,
                    inboundReservation.Provider,
                    config.EmpresaId,
                    turma.EstabelecimentoId);

                baseLog = BuildBaseLog(
                    config,
                    webhookLog,
                    inboundReservation,
                    operationType,
                    resolvedMember.ClienteAcademia,
                    turma,
                    resolvedMember.ResolutionStrategy);

                if (reservationMapping != null && existingReservation != null)
                {
                    baseLog.WithInternals(
                        resolvedMember.ClienteAcademia.Id,
                        turma.Id,
                        existingReservation.Id,
                        null);

                    if (operationType == PartnerOperationType.Checkin)
                    {
                        return await ProcessCheckinAsync(
                            config,
                            turma,
                            inboundReservation,
                            webhookLog,
                            resolvedMember,
                            reservationMapping,
                            existingReservation,
                            baseLog,
                            cancellationToken);
                    }

                    reservationMapping.AtualizarSync(
                        inboundReservation.ExternalReservationId,
                        inboundReservation.ExternalMemberId,
                        inboundReservation.Status);

                    await _unitOfWork.PartnerReservationMappingRepository.Atualizar(reservationMapping);

                    return await RegistrarResultadoAsync(
                        baseLog.WithDecision(
                            PartnerOperationDecisionType.Applied,
                            "PARTNER_RESERVA_JA_VINCULADA",
                            "A reserva do parceiro ja estava vinculada a uma reserva interna ativa."),
                        permitido: true,
                        mutated: true);
                }

                var existingSameClass =
                    await _unitOfWork.ReservaAulaRepository.BuscarReservaAtivaPorTurmaEClienteAsync(
                        turma.Id,
                        resolvedMember.ClienteAcademia.Id);

                if (operationType == PartnerOperationType.Checkin)
                {
                    return await ProcessCheckinAsync(
                        config,
                        turma,
                        inboundReservation,
                        webhookLog,
                        resolvedMember,
                        reservationMapping,
                        existingSameClass,
                        baseLog,
                        cancellationToken);
                }

                if (existingSameClass != null)
                {
                    var mapping = new PartnerReservationMapping
                    {
                        Provider = inboundReservation.Provider,
                        ReservaAulaId = existingSameClass.Id
                    };

                    mapping.AtualizarSync(
                        inboundReservation.ExternalReservationId,
                        inboundReservation.ExternalMemberId,
                        inboundReservation.Status);

                    await _unitOfWork.PartnerReservationMappingRepository.Cadastrar(mapping);

                    return await RegistrarResultadoAsync(
                        baseLog
                            .WithInternals(
                                resolvedMember.ClienteAcademia.Id,
                                turma.Id,
                                existingSameClass.Id,
                                null)
                            .WithDecision(
                                PartnerOperationDecisionType.Applied,
                                "PARTNER_RESERVA_VINCULADA_A_RESERVA_EXISTENTE",
                                "A reserva externa foi conciliada com uma reserva interna ja existente."),
                        permitido: true,
                        mutated: true);
                }

                var reservationContext = BuildOperationalContext(
                    config,
                    PartnerReservationScopes);

                var reservationDecision = await _reservaElegibilidadeService.AvaliarAsync(
                    new ReservaElegibilidadeAvaliacaoDto
                    {
                        ClienteAcademiaId = resolvedMember.ClienteAcademia.Id,
                        OperationalContext = reservationContext,
                        TurmaAulaId = turma.Id
                    },
                    cancellationToken);

                if (!reservationDecision.Permitido)
                {
                    return await RegistrarResultadoAsync(
                        baseLog.WithDecision(
                            PartnerOperationDecisionType.Blocked,
                            reservationDecision.Codigo,
                            reservationDecision.Mensagem,
                            reservationDecision.Motivos,
                            reservationDecision.ElegibilidadeOperacional),
                        permitido: false,
                        mutated: false);
                }

                if (operationType == PartnerOperationType.Reservation)
                {
                    return await _unitOfWork.ExecuteInTransactionAsync(async () =>
                    {
                        var newReservation = new ReservaAula();
                        newReservation.AtualizarDados(
                            turma.Id,
                            resolvedMember.ClienteAcademia.Id,
                            reservationDecision.StatusReservaSugerido ?? "Reservada",
                            DateTime.UtcNow,
                            BuildReservationObservation(inboundReservation, webhookLog.Id));

                        await _unitOfWork.ReservaAulaRepository.Cadastrar(newReservation);

                        var newMapping = new PartnerReservationMapping
                        {
                            Provider = inboundReservation.Provider,
                            ReservaAulaId = newReservation.Id
                        };

                        newMapping.AtualizarSync(
                            inboundReservation.ExternalReservationId,
                            inboundReservation.ExternalMemberId,
                            inboundReservation.Status);

                        await _unitOfWork.PartnerReservationMappingRepository.Cadastrar(newMapping);

                        return await RegistrarResultadoAsync(
                            baseLog
                                .WithInternals(
                                    resolvedMember.ClienteAcademia.Id,
                                    turma.Id,
                                    newReservation.Id,
                                    null)
                                .WithDecision(
                                    PartnerOperationDecisionType.Applied,
                                    reservationDecision.Codigo,
                                    reservationDecision.Mensagem,
                                    reservationDecision.Motivos,
                                    reservationDecision.ElegibilidadeOperacional),
                            permitido: true,
                            mutated: true);
                    });
                }
            }
            catch (PartnerMemberNotMappedException ex)
            {
                baseLog ??= BuildBaseLog(
                    config,
                    webhookLog,
                    inboundReservation,
                    operationType,
                    null,
                    turma,
                    ex.ResolutionStrategy);

                return await RegistrarResultadoAsync(
                    baseLog.WithDecision(
                        PartnerOperationDecisionType.IgnoredNotMapped,
                        ex.Codigo,
                        ex.Message),
                    permitido: null,
                    mutated: false);
            }

            throw new InvalidOperationException("Tipo de operacao de parceiro nao suportado.");
        }

        public async Task<PartnerOperationDecisionResultDto> EvaluateWellhubEligibilityAsync(
            PartnerIntegrationConfig config,
            string identifier,
            WellhubEligibilityLookupResultDto? externalLookup = null,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(config);

            var normalizedIdentifier = identifier?.Trim();
            if (string.IsNullOrWhiteSpace(normalizedIdentifier))
            {
                return await RegistrarResultadoAsync(
                    BuildBaseLog(
                            config,
                            webhookLog: null,
                            inboundReservation: null,
                            PartnerOperationType.EligibilityLookup,
                            cliente: null,
                            turma: null,
                            resolutionStrategy: "IdentifierInvalid")
                        .WithDecision(
                            PartnerOperationDecisionType.Evaluated,
                            "PARTNER_IDENTIFIER_INVALIDO",
                            "Nenhum identificador valido foi informado para consultar a elegibilidade oficial."),
                    permitido: null,
                    partnerEligibilityEligible: externalLookup?.Eligible,
                    mutated: false);
            }

            var resolvedMember = await ResolveMemberForLookupAsync(
                normalizedIdentifier,
                PartnerProviderType.Wellhub,
                config.EmpresaId,
                config.EstabelecimentoId);

            if (resolvedMember == null)
            {
                return await RegistrarResultadoAsync(
                    BuildBaseLog(
                            config,
                            webhookLog: null,
                            inboundReservation: null,
                            PartnerOperationType.EligibilityLookup,
                            cliente: null,
                            turma: null,
                            resolutionStrategy: "Unresolved")
                        .WithExternals(
                            normalizedIdentifier,
                            null,
                            null,
                            null,
                            null)
                        .WithDecision(
                            PartnerOperationDecisionType.Evaluated,
                            "PARTNER_MEMBER_NOT_RESOLVED",
                            "Nao foi possivel resolver um aluno interno para o identificador informado."),
                    permitido: null,
                    partnerEligibilityEligible: externalLookup?.Eligible,
                    mutated: false);
            }

            var operationalContext = BuildOperationalContext(config, PartnerReservationScopes);
            var officialDecision = await _alunoElegibilidadeService.AvaliarAsync(
                resolvedMember.ClienteAcademia.Id,
                operationalContext,
                AlunoOperacaoTipo.ReservaAula,
                cancellationToken);

            return await RegistrarResultadoAsync(
                BuildBaseLog(
                        config,
                        webhookLog: null,
                        inboundReservation: null,
                        PartnerOperationType.EligibilityLookup,
                        resolvedMember.ClienteAcademia,
                        turma: null,
                        resolvedMember.ResolutionStrategy)
                    .WithExternals(
                        normalizedIdentifier,
                        null,
                        null,
                        null,
                        null)
                    .WithDecision(
                        officialDecision.Permitido
                            ? PartnerOperationDecisionType.Evaluated
                            : PartnerOperationDecisionType.Blocked,
                        officialDecision.Codigo,
                        officialDecision.Mensagem,
                        officialDecision.MotivosBloqueio,
                        officialDecision),
                permitido: officialDecision.Permitido,
                partnerEligibilityEligible: externalLookup?.Eligible,
                mutated: false);
        }

        private async Task<PartnerOperationDecisionResultDto> ProcessCancellationAsync(
            PartnerIntegrationConfig config,
            TurmaAula turma,
            PartnerReservationInboundDto inboundReservation,
            PartnerWebhookLog webhookLog,
            PartnerReservationMapping? reservationMapping,
            ReservaAula? existingReservation)
        {
            var baseLog = BuildBaseLog(
                config,
                webhookLog,
                inboundReservation,
                ResolveOperationType(inboundReservation.Status),
                cliente: null,
                turma,
                resolutionStrategy: reservationMapping == null
                    ? "ReservationMappingMissing"
                    : "PartnerReservationMapping");

            if (reservationMapping == null || existingReservation == null)
            {
                return await RegistrarResultadoAsync(
                    baseLog.WithDecision(
                        PartnerOperationDecisionType.IgnoredNotMapped,
                        "PARTNER_CANCELAMENTO_SEM_RESERVA_VINCULADA",
                        "O parceiro informou cancelamento/no-show para uma reserva ainda nao vinculada internamente."),
                    permitido: null,
                    mutated: false);
            }

            var shouldPromoteWaitingList = StatusOccupiesSlot(existingReservation.Status);

            await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                existingReservation.AtualizarStatus(
                    inboundReservation.Status,
                    BuildReservationObservation(inboundReservation, webhookLog.Id));
                await _unitOfWork.ReservaAulaRepository.Atualizar(existingReservation);

                reservationMapping.AtualizarSync(
                    inboundReservation.ExternalReservationId,
                    inboundReservation.ExternalMemberId,
                    inboundReservation.Status);
                await _unitOfWork.PartnerReservationMappingRepository.Atualizar(reservationMapping);

                await _unitOfWork.CommitAsync();

                if (shouldPromoteWaitingList)
                {
                    await PromoteWaitingListAsync(existingReservation.TurmaAulaId);
                }
            });

            return await RegistrarResultadoAsync(
                baseLog
                    .WithInternals(
                        existingReservation.ClienteAcademiaId,
                        turma.Id,
                        existingReservation.Id,
                        null)
                    .WithDecision(
                        PartnerOperationDecisionType.Applied,
                        "PARTNER_RESERVA_CANCELADA",
                        "O cancelamento/no-show do parceiro foi sincronizado com a reserva interna."),
                permitido: true,
                mutated: true);
        }

        private async Task<PartnerOperationDecisionResultDto> ProcessCheckinAsync(
            PartnerIntegrationConfig config,
            TurmaAula turma,
            PartnerReservationInboundDto inboundReservation,
            PartnerWebhookLog webhookLog,
            ResolvedPartnerMember resolvedMember,
            PartnerReservationMapping? existingReservationMapping,
            ReservaAula? existingReservation,
            OperationLogDraft baseLog,
            CancellationToken cancellationToken)
        {
            var checkinContext = BuildOperationalContext(config, PartnerCheckinScopes);
            var localReservation = existingReservation;
            var reservationMapping = existingReservationMapping;
            var reservationIdLogavel = existingReservation?.Id;

            if (localReservation == null && !config.SyncReservations)
            {
                return await RegistrarResultadoAsync(
                    baseLog.WithDecision(
                        PartnerOperationDecisionType.IgnoredConfiguration,
                        "PARTNER_SYNC_RESERVATIONS_DISABLED_FOR_CHECKIN",
                        "O parceiro tentou registrar check-in sem reserva local, mas a sincronizacao de reservas esta desabilitada."),
                    permitido: null,
                    mutated: false);
            }

            var existingCheckin = await _unitOfWork.CheckinRepository.BuscarCheckinLiberadoPorTurmaEClienteNoDiaAsync(
                resolvedMember.ClienteAcademia.Id,
                turma.Id,
                turma.DataAula);

            if (existingCheckin != null)
            {
                if (!string.IsNullOrWhiteSpace(inboundReservation.ExternalCheckinId))
                {
                    var existingCheckinMapping =
                        await _unitOfWork.PartnerCheckinMappingRepository.BuscarPorExternalCheckinAsync(
                            inboundReservation.ExternalCheckinId,
                            inboundReservation.Provider);

                    if (existingCheckinMapping == null)
                    {
                        var partnerCheckinMapping = new PartnerCheckinMapping
                        {
                            Provider = inboundReservation.Provider,
                            CheckinId = existingCheckin.Id
                        };
                        partnerCheckinMapping.AtualizarDados(
                            inboundReservation.ExternalCheckinId,
                            inboundReservation.ValidationToken,
                            inboundReservation.Status);
                        await _unitOfWork.PartnerCheckinMappingRepository.Cadastrar(partnerCheckinMapping);
                    }
                }

                return await RegistrarResultadoAsync(
                    baseLog
                        .WithInternals(
                            resolvedMember.ClienteAcademia.Id,
                            turma.Id,
                            localReservation?.Id ?? existingCheckin.ReservaAulaId,
                            existingCheckin.Id)
                        .WithDecision(
                            PartnerOperationDecisionType.IgnoredIdempotent,
                            "PARTNER_CHECKIN_JA_EXISTENTE",
                            "O check-in da turma ja estava registrado internamente e o evento foi tratado como replay idempotente."),
                    permitido: null,
                    mutated: false);
            }

            try
            {
                return await _unitOfWork.ExecuteInTransactionAsync(async () =>
                {
                    ReservaElegibilidadeResultadoDto? reservationDecision = null;

                    if (localReservation == null)
                    {
                        reservationDecision = await _reservaElegibilidadeService.AvaliarAsync(
                            new ReservaElegibilidadeAvaliacaoDto
                            {
                                ClienteAcademiaId = resolvedMember.ClienteAcademia.Id,
                                OperationalContext = checkinContext,
                                TurmaAulaId = turma.Id
                            },
                            cancellationToken);

                        if (!reservationDecision.Permitido)
                        {
                            throw new PartnerOperationAbortException(
                                reservationDecision.Codigo,
                                reservationDecision.Mensagem,
                                reservationDecision.Motivos,
                                reservationDecision.ElegibilidadeOperacional,
                                null);
                        }

                        localReservation = new ReservaAula();
                        localReservation.AtualizarDados(
                            turma.Id,
                            resolvedMember.ClienteAcademia.Id,
                            reservationDecision.StatusReservaSugerido ?? "Reservada",
                            DateTime.UtcNow,
                            BuildReservationObservation(inboundReservation, webhookLog.Id));
                        await _unitOfWork.ReservaAulaRepository.Cadastrar(localReservation);

                        reservationMapping = new PartnerReservationMapping
                        {
                            Provider = inboundReservation.Provider,
                            ReservaAulaId = localReservation.Id
                        };
                        reservationMapping.AtualizarSync(
                            inboundReservation.ExternalReservationId,
                            inboundReservation.ExternalMemberId,
                            inboundReservation.Status);
                        await _unitOfWork.PartnerReservationMappingRepository.Cadastrar(reservationMapping);
                    }
                    else if (reservationMapping == null)
                    {
                        reservationMapping = new PartnerReservationMapping
                        {
                            Provider = inboundReservation.Provider,
                            ReservaAulaId = localReservation.Id
                        };
                        reservationMapping.AtualizarSync(
                            inboundReservation.ExternalReservationId,
                            inboundReservation.ExternalMemberId,
                            inboundReservation.Status);
                        await _unitOfWork.PartnerReservationMappingRepository.Cadastrar(reservationMapping);
                    }
                    else
                    {
                        reservationMapping.AtualizarSync(
                            inboundReservation.ExternalReservationId,
                            inboundReservation.ExternalMemberId,
                            inboundReservation.Status);
                        await _unitOfWork.PartnerReservationMappingRepository.Atualizar(reservationMapping);
                    }

                    var checkinDecision = await _checkinElegibilidadeService.AvaliarAsync(
                        new CheckinElegibilidadeAvaliacaoDto
                        {
                            ClienteAcademiaId = resolvedMember.ClienteAcademia.Id,
                            OperationalContext = checkinContext,
                            TurmaAulaId = turma.Id,
                            ReservaAulaId = localReservation.Id,
                            Origem = "Aula"
                        },
                        cancellationToken);

                    if (!checkinDecision.PermiteRegistrar)
                    {
                        throw new PartnerOperationAbortException(
                            checkinDecision.Codigo,
                            checkinDecision.Mensagem,
                            checkinDecision.Motivos,
                            checkinDecision.ElegibilidadeOperacional,
                            reservationIdLogavel);
                    }

                    if (checkinDecision.AtualizarReservaParaPresente)
                    {
                        localReservation.AtualizarStatus("Presente", localReservation.Observacao);
                        await _unitOfWork.ReservaAulaRepository.Atualizar(localReservation);
                    }

                    var checkin = new Checkin();
                    checkin.AtualizarDados(
                        resolvedMember.ClienteAcademia.Id,
                        turma.EstabelecimentoId,
                        turma.Id,
                        localReservation.Id,
                        inboundReservation.OccurrenceDateUtc == default
                            ? DateTime.UtcNow
                            : inboundReservation.OccurrenceDateUtc,
                        checkinDecision.StatusCheckinSugerido,
                        checkinDecision.OrigemSugerida,
                        BuildCheckinObservation(inboundReservation, webhookLog.Id));
                    await _unitOfWork.CheckinRepository.Cadastrar(checkin);

                    if (!string.IsNullOrWhiteSpace(inboundReservation.ExternalCheckinId))
                    {
                        var checkinMapping = new PartnerCheckinMapping
                        {
                            Provider = inboundReservation.Provider,
                            CheckinId = checkin.Id
                        };
                        checkinMapping.AtualizarDados(
                            inboundReservation.ExternalCheckinId,
                            inboundReservation.ValidationToken,
                            inboundReservation.Status);
                        await _unitOfWork.PartnerCheckinMappingRepository.Cadastrar(checkinMapping);
                    }

                    return await RegistrarResultadoAsync(
                        baseLog
                            .WithInternals(
                                resolvedMember.ClienteAcademia.Id,
                                turma.Id,
                                localReservation.Id,
                                checkin.Id)
                            .WithDecision(
                                PartnerOperationDecisionType.Applied,
                                checkinDecision.Codigo,
                                checkinDecision.Mensagem,
                                checkinDecision.Motivos,
                                checkinDecision.ElegibilidadeOperacional),
                        permitido: true,
                        mutated: true);
                });
            }
            catch (PartnerOperationAbortException ex)
            {
                return await RegistrarResultadoAsync(
                    baseLog
                        .WithInternals(
                            resolvedMember.ClienteAcademia.Id,
                            turma.Id,
                            ex.ReservaAulaId,
                            null)
                        .WithDecision(
                            PartnerOperationDecisionType.Blocked,
                            ex.Codigo,
                            ex.Mensagem,
                            ex.Motivos,
                            ex.ElegibilidadeOperacional),
                    permitido: false,
                    mutated: false);
            }
        }

        private async Task<ResolvedPartnerMember> ResolveMemberAsync(
            PartnerReservationInboundDto inboundReservation,
            PartnerProviderType provider,
            int expectedEmpresaId,
            int expectedEstabelecimentoId)
        {
            PartnerMemberMapping? memberMapping = null;
            if (!string.IsNullOrWhiteSpace(inboundReservation.ExternalMemberId))
            {
                memberMapping =
                    await _unitOfWork.PartnerMemberMappingRepository.BuscarPorExternalMemberAsync(
                        inboundReservation.ExternalMemberId,
                        provider);

                memberMapping ??=
                    await _unitOfWork.PartnerMemberMappingRepository.BuscarPorExternalMemberAsync(
                        inboundReservation.ExternalMemberId,
                        PartnerProviderType.Unknown);
            }

            Domain.Entities.ClientesAcademia? cliente = null;
            var resolutionStrategy = string.Empty;

            if (memberMapping != null)
            {
                cliente = await _unitOfWork.ClientesAcademiaRepository.BuscarPorIdAsync(memberMapping.ClienteAcademiaId);
                resolutionStrategy = memberMapping.Provider == provider
                    ? "PartnerMemberMapping"
                    : "PartnerMemberMappingAutoHeal";
            }

            if (cliente == null && !string.IsNullOrWhiteSpace(inboundReservation.Email))
            {
                cliente =
                    await _unitOfWork.ClientesAcademiaRepository.BuscarPorUsuarioOuEmailNoContextoAsync(
                        null,
                        inboundReservation.Email,
                        expectedEmpresaId,
                        expectedEstabelecimentoId);

                if (cliente != null)
                {
                    resolutionStrategy = "EmailFallback";
                }
            }

            if (cliente == null)
            {
                throw new PartnerMemberNotMappedException(
                    "PARTNER_MEMBER_NOT_RESOLVED",
                    "O parceiro nao informou dados suficientes para localizar o aluno interno no contexto da unidade.",
                    string.IsNullOrWhiteSpace(resolutionStrategy) ? "Unresolved" : resolutionStrategy);
            }

            if (cliente.EmpresaId != expectedEmpresaId || cliente.EstabelecimentoId != expectedEstabelecimentoId)
            {
                throw new PartnerMemberNotMappedException(
                    "PARTNER_MEMBER_OUT_OF_CONTEXT",
                    "O aluno localizado para o parceiro nao pertence ao contexto operacional da turma sincronizada.",
                    string.IsNullOrWhiteSpace(resolutionStrategy) ? "ContextMismatch" : resolutionStrategy);
            }

            memberMapping ??= await _unitOfWork.PartnerMemberMappingRepository.BuscarPorClienteAsync(
                cliente.Id,
                provider);

            if (memberMapping == null)
            {
                memberMapping = new PartnerMemberMapping
                {
                    Provider = provider
                };
                memberMapping.AtualizarDados(
                    inboundReservation.ExternalMemberId,
                    cliente.Id,
                    inboundReservation.Email,
                    inboundReservation.Document,
                    "Ativo");
                await _unitOfWork.PartnerMemberMappingRepository.Cadastrar(memberMapping);
            }
            else
            {
                if (memberMapping.Provider == PartnerProviderType.Unknown)
                {
                    memberMapping.Provider = provider;
                }

                memberMapping.AtualizarDados(
                    string.IsNullOrWhiteSpace(inboundReservation.ExternalMemberId)
                        ? memberMapping.ExternalMemberId
                        : inboundReservation.ExternalMemberId,
                    cliente.Id,
                    inboundReservation.Email ?? memberMapping.Email,
                    inboundReservation.Document ?? memberMapping.Document,
                    "Ativo");
                await _unitOfWork.PartnerMemberMappingRepository.Atualizar(memberMapping);
            }

            return new ResolvedPartnerMember
            {
                ClienteAcademia = cliente,
                Mapping = memberMapping,
                ResolutionStrategy = resolutionStrategy
            };
        }

        private async Task<ResolvedPartnerMember?> ResolveMemberForLookupAsync(
            string identifier,
            PartnerProviderType provider,
            int expectedEmpresaId,
            int expectedEstabelecimentoId)
        {
            PartnerMemberMapping? memberMapping = null;
            Domain.Entities.ClientesAcademia? cliente = null;
            var resolutionStrategy = string.Empty;

            memberMapping =
                await _unitOfWork.PartnerMemberMappingRepository.BuscarPorExternalMemberAsync(
                    identifier,
                    provider);

            memberMapping ??=
                await _unitOfWork.PartnerMemberMappingRepository.BuscarPorExternalMemberAsync(
                    identifier,
                    PartnerProviderType.Unknown);

            if (memberMapping != null)
            {
                cliente = await _unitOfWork.ClientesAcademiaRepository.BuscarPorIdAsync(memberMapping.ClienteAcademiaId);
                resolutionStrategy = memberMapping.Provider == provider
                    ? "PartnerMemberMapping"
                    : "PartnerMemberMappingAutoHeal";
            }

            if (cliente == null && identifier.Contains('@', StringComparison.Ordinal))
            {
                cliente =
                    await _unitOfWork.ClientesAcademiaRepository.BuscarPorUsuarioOuEmailNoContextoAsync(
                        null,
                        identifier,
                        expectedEmpresaId,
                        expectedEstabelecimentoId);

                if (cliente != null)
                {
                    resolutionStrategy = "EmailFallback";
                }
            }

            if (cliente == null)
            {
                return null;
            }

            if (cliente.EmpresaId != expectedEmpresaId || cliente.EstabelecimentoId != expectedEstabelecimentoId)
            {
                return null;
            }

            memberMapping ??= await _unitOfWork.PartnerMemberMappingRepository.BuscarPorClienteAsync(
                cliente.Id,
                provider);

            if (memberMapping != null && memberMapping.Provider == PartnerProviderType.Unknown)
            {
                memberMapping.Provider = provider;
                await _unitOfWork.PartnerMemberMappingRepository.Atualizar(memberMapping);
            }

            return new ResolvedPartnerMember
            {
                ClienteAcademia = cliente,
                Mapping = memberMapping,
                ResolutionStrategy = resolutionStrategy
            };
        }

        private static OperationalContextSnapshotDto BuildOperationalContext(
            PartnerIntegrationConfig config,
            IReadOnlyCollection<string> scopes)
        {
            var assignment = new OperationalAssignmentDto
            {
                EmpresaId = config.EmpresaId,
                EstabelecimentoId = config.EstabelecimentoId,
                CargoId = null,
                CargoNome = "PartnerIntegration",
                Scopes = scopes.ToArray(),
                Source = "PartnerIntegration"
            };

            return new OperationalContextSnapshotDto
            {
                Session = new CurrentSessionContext
                {
                    IsAuthenticated = true,
                    UserId = $"partner:{config.Provider}:{config.Id}",
                    UserName = $"{config.Provider}:{config.Id}",
                    FullName = $"Partner {config.Provider}",
                    Roles = new[] { "PARTNER_INTEGRATION" },
                    EmpresaIds = new[] { config.EmpresaId },
                    EstabelecimentoIds = new[] { config.EstabelecimentoId },
                    ActiveEmpresaId = config.EmpresaId,
                    ActiveEstabelecimentoId = config.EstabelecimentoId,
                    ActiveProfile = "PARTNER_INTEGRATION",
                    ActiveCargoNome = "PartnerIntegration",
                    Scopes = scopes.ToArray(),
                    OperationalAssignments = new[]
                    {
                        new CurrentOperationalAssignment
                        {
                            EmpresaId = config.EmpresaId,
                            EstabelecimentoId = config.EstabelecimentoId,
                            CargoId = null,
                            CargoNome = "PartnerIntegration",
                            Scopes = scopes.ToArray(),
                            Source = "PartnerIntegration"
                        }
                    }
                },
                Membership = new MembershipSnapshotDto
                {
                    UserId = $"partner:{config.Provider}:{config.Id}",
                    UserName = $"{config.Provider}:{config.Id}",
                    FullName = $"Partner {config.Provider}",
                    Roles = new[] { "PARTNER_INTEGRATION" },
                    EmpresaIds = new[] { config.EmpresaId },
                    EstabelecimentoIds = new[] { config.EstabelecimentoId },
                    ActiveEmpresaId = config.EmpresaId,
                    ActiveEstabelecimentoId = config.EstabelecimentoId,
                    ActiveProfile = "PARTNER_INTEGRATION",
                    ActiveCargoNome = "PartnerIntegration",
                    Scopes = scopes.ToArray(),
                    OperationalAssignments = new[] { assignment }
                },
                ActiveAssignment = assignment,
                ActiveEmpresaId = config.EmpresaId,
                ActiveEstabelecimentoId = config.EstabelecimentoId,
                ActiveProfile = "PARTNER_INTEGRATION",
                ActiveCargoNome = "PartnerIntegration",
                Scopes = scopes.ToArray()
            };
        }

        private async Task PromoteWaitingListAsync(long turmaAulaId)
        {
            var turma = await _unitOfWork.TurmaAulaRepository.BuscarPorIdAsync(turmaAulaId);
            if (turma == null)
            {
                return;
            }

            var ocupacao = await _unitOfWork.ReservaAulaRepository.ContarReservasOcupandoVagaAsync(turmaAulaId);
            if (ocupacao >= turma.CapacidadeMaxima)
            {
                return;
            }

            var waitingReservation = await _unitOfWork.ReservaAulaRepository.BuscarPrimeiraListaEsperaAsync(turmaAulaId);
            if (waitingReservation == null)
            {
                return;
            }

            waitingReservation.AtualizarStatus("Reservada", waitingReservation.Observacao);
            await _unitOfWork.ReservaAulaRepository.Atualizar(waitingReservation);
        }

        private static bool StatusOccupiesSlot(string? status)
        {
            return string.Equals(status, "Reservada", StringComparison.OrdinalIgnoreCase)
                || string.Equals(status, "Presente", StringComparison.OrdinalIgnoreCase);
        }

        private async Task<PartnerOperationDecisionResultDto> RegistrarResultadoAsync(
            OperationLogDraft draft,
            bool? permitido,
            bool mutated,
            bool? partnerEligibilityEligible = null)
        {
            var log = new PartnerOperationLog
            {
                Provider = draft.Provider,
                OperationType = draft.OperationType,
                CreatedAt = DateTime.UtcNow,
                PartnerEligibilityEligible = partnerEligibilityEligible,
                ResolutionStrategy = draft.ResolutionStrategy
            };

            log.VincularContexto(draft.ConfigId, draft.EmpresaId, draft.EstabelecimentoId);
            log.WebhookLogId = draft.WebhookLogId;
            log.VincularRecursosInternos(
                draft.ClienteAcademiaId,
                draft.TurmaAulaId,
                draft.ReservaAulaId,
                draft.CheckinId);
            log.VincularRecursosExternos(
                draft.ExternalMemberId,
                draft.ExternalOccurrenceId,
                draft.ExternalReservationId,
                draft.ExternalCheckinId,
                draft.ExternalStatus);
            log.AtualizarDecisao(
                draft.DecisionType,
                draft.Codigo,
                draft.Mensagem,
                draft.MotivosSnapshot,
                draft.ElegibilidadeOperacional?.ContratoAlunoId,
                draft.ElegibilidadeOperacional?.MensalidadeContratoBloqueanteId,
                draft.ElegibilidadeOperacional?.ContratoOperacionalFonte,
                draft.ElegibilidadeOperacional?.FinanceiroOperacionalFonte);

            await _unitOfWork.PartnerOperationLogRepository.Cadastrar(log);

            return new PartnerOperationDecisionResultDto
            {
                OperationLogId = log.Id,
                Provider = draft.Provider,
                OperationType = draft.OperationType,
                DecisionType = draft.DecisionType,
                Mutated = mutated,
                Permitido = permitido,
                HttpStatusCode = draft.HttpStatusCode,
                ConfigId = draft.ConfigId,
                WebhookLogId = draft.WebhookLogId,
                EmpresaId = draft.EmpresaId,
                EstabelecimentoId = draft.EstabelecimentoId,
                ClienteAcademiaId = draft.ClienteAcademiaId,
                TurmaAulaId = draft.TurmaAulaId,
                ReservaAulaId = draft.ReservaAulaId,
                CheckinId = draft.CheckinId,
                ExternalMemberId = draft.ExternalMemberId,
                ExternalOccurrenceId = draft.ExternalOccurrenceId,
                ExternalReservationId = draft.ExternalReservationId,
                ExternalCheckinId = draft.ExternalCheckinId,
                ExternalStatus = draft.ExternalStatus,
                PartnerEligibilityEligible = partnerEligibilityEligible,
                ResolutionStrategy = draft.ResolutionStrategy,
                Codigo = draft.Codigo,
                Mensagem = draft.Mensagem,
                Motivos = draft.Motivos,
                ElegibilidadeOperacional = draft.ElegibilidadeOperacional
            };
        }

        private static PartnerOperationType ResolveOperationType(string? status)
        {
            if (string.Equals(status, "Presente", StringComparison.OrdinalIgnoreCase))
            {
                return PartnerOperationType.Checkin;
            }

            if (string.Equals(status, "Cancelada", StringComparison.OrdinalIgnoreCase))
            {
                return PartnerOperationType.ReservationCancellation;
            }

            if (string.Equals(status, "NoShow", StringComparison.OrdinalIgnoreCase))
            {
                return PartnerOperationType.ReservationNoShow;
            }

            return PartnerOperationType.Reservation;
        }

        private static bool RequiresReservationSync(PartnerOperationType operationType)
        {
            return operationType is
                PartnerOperationType.Reservation or
                PartnerOperationType.ReservationCancellation or
                PartnerOperationType.ReservationNoShow;
        }

        private static string BuildReservationObservation(
            PartnerReservationInboundDto inboundReservation,
            long webhookLogId)
        {
            return
                $"Reserva reconciliada pela elegibilidade oficial. provider={inboundReservation.Provider}; reservation={inboundReservation.ExternalReservationId}; webhookLogId={webhookLogId};";
        }

        private static string BuildCheckinObservation(
            PartnerReservationInboundDto inboundReservation,
            long webhookLogId)
        {
            return
                $"Check-in reconciliado pela elegibilidade oficial. provider={inboundReservation.Provider}; reservation={inboundReservation.ExternalReservationId}; checkin={inboundReservation.ExternalCheckinId}; webhookLogId={webhookLogId};";
        }

        private static string SerializeMotivos(IReadOnlyCollection<AlunoMotivoBloqueioDto> motivos)
        {
            if (motivos.Count == 0)
            {
                return "[]";
            }

            return JsonSerializer.Serialize(
                motivos.Select(x => new
                {
                    x.Motivo,
                    x.Codigo,
                    x.Mensagem,
                    x.Bloqueante
                }));
        }

        private sealed class ResolvedPartnerMember
        {
            public required Domain.Entities.ClientesAcademia ClienteAcademia { get; init; }
            public PartnerMemberMapping? Mapping { get; init; }
            public string? ResolutionStrategy { get; init; }
        }

        private sealed class PartnerMemberNotMappedException : Exception
        {
            public PartnerMemberNotMappedException(
                string codigo,
                string mensagem,
                string? resolutionStrategy)
                : base(mensagem)
            {
                Codigo = codigo;
                ResolutionStrategy = resolutionStrategy;
            }

            public string Codigo { get; }
            public string? ResolutionStrategy { get; }
        }

        private sealed class PartnerOperationAbortException : Exception
        {
            public PartnerOperationAbortException(
                string? codigo,
                string? mensagem,
                IReadOnlyCollection<AlunoMotivoBloqueioDto> motivos,
                AlunoElegibilidadeOperacionalDto? elegibilidadeOperacional,
                long? reservaAulaId)
            {
                Codigo = codigo;
                Mensagem = mensagem ?? string.Empty;
                Motivos = motivos;
                ElegibilidadeOperacional = elegibilidadeOperacional;
                ReservaAulaId = reservaAulaId;
            }

            public string? Codigo { get; }
            public string Mensagem { get; }
            public IReadOnlyCollection<AlunoMotivoBloqueioDto> Motivos { get; }
            public AlunoElegibilidadeOperacionalDto? ElegibilidadeOperacional { get; }
            public long? ReservaAulaId { get; }
        }

        private sealed class OperationLogDraft
        {
            public PartnerProviderType Provider { get; init; }
            public long? ConfigId { get; init; }
            public long? WebhookLogId { get; init; }
            public int? EmpresaId { get; init; }
            public int? EstabelecimentoId { get; init; }
            public PartnerOperationType OperationType { get; init; }
            public PartnerOperationDecisionType DecisionType { get; private set; }
            public long? ClienteAcademiaId { get; private set; }
            public long? TurmaAulaId { get; private set; }
            public long? ReservaAulaId { get; private set; }
            public long? CheckinId { get; private set; }
            public string? ExternalMemberId { get; private set; }
            public string? ExternalOccurrenceId { get; private set; }
            public string? ExternalReservationId { get; private set; }
            public string? ExternalCheckinId { get; private set; }
            public string? ExternalStatus { get; private set; }
            public string? ResolutionStrategy { get; set; }
            public int HttpStatusCode { get; private set; } = 200;
            public string? Codigo { get; private set; }
            public string Mensagem { get; private set; } = string.Empty;
            public IReadOnlyCollection<AlunoMotivoBloqueioDto> Motivos { get; private set; } =
                Array.Empty<AlunoMotivoBloqueioDto>();
            public string? MotivosSnapshot { get; private set; }
            public AlunoElegibilidadeOperacionalDto? ElegibilidadeOperacional { get; private set; }

            public OperationLogDraft WithInternals(
                long? clienteAcademiaId,
                long? turmaAulaId,
                long? reservaAulaId,
                long? checkinId)
            {
                ClienteAcademiaId = clienteAcademiaId;
                TurmaAulaId = turmaAulaId;
                ReservaAulaId = reservaAulaId;
                CheckinId = checkinId;
                return this;
            }

            public OperationLogDraft WithExternals(
                string? externalMemberId,
                string? externalOccurrenceId,
                string? externalReservationId,
                string? externalCheckinId,
                string? externalStatus)
            {
                ExternalMemberId = externalMemberId;
                ExternalOccurrenceId = externalOccurrenceId;
                ExternalReservationId = externalReservationId;
                ExternalCheckinId = externalCheckinId;
                ExternalStatus = externalStatus;
                return this;
            }

            public OperationLogDraft WithDecision(
                PartnerOperationDecisionType decisionType,
                string? codigo,
                string? mensagem,
                IReadOnlyCollection<AlunoMotivoBloqueioDto>? motivos = null,
                AlunoElegibilidadeOperacionalDto? elegibilidadeOperacional = null)
            {
                DecisionType = decisionType;
                Codigo = codigo;
                Mensagem = mensagem ?? string.Empty;
                Motivos = motivos ?? Array.Empty<AlunoMotivoBloqueioDto>();
                MotivosSnapshot = SerializeMotivos(Motivos);
                ElegibilidadeOperacional = elegibilidadeOperacional;
                HttpStatusCode = decisionType == PartnerOperationDecisionType.Blocked
                    ? 422
                    : 200;
                return this;
            }

            public OperationLogDraft WithDecision(
                PartnerOperationDecisionType decisionType,
                string? codigo,
                string? mensagem)
            {
                return WithDecision(decisionType, codigo, mensagem, null, null);
            }
        }

        private static OperationLogDraft BuildBaseLog(
            PartnerIntegrationConfig config,
            PartnerWebhookLog? webhookLog,
            PartnerReservationInboundDto? inboundReservation,
            PartnerOperationType operationType,
            Domain.Entities.ClientesAcademia? cliente,
            TurmaAula? turma,
            string? resolutionStrategy)
        {
            return new OperationLogDraft
            {
                Provider = config.Provider,
                ConfigId = config.Id,
                WebhookLogId = webhookLog?.Id,
                EmpresaId = config.EmpresaId,
                EstabelecimentoId = config.EstabelecimentoId,
                OperationType = operationType,
                ResolutionStrategy = resolutionStrategy
            }
            .WithInternals(
                cliente?.Id,
                turma?.Id,
                null,
                null)
            .WithExternals(
                inboundReservation?.ExternalMemberId,
                inboundReservation?.ExternalOccurrenceId,
                inboundReservation?.ExternalReservationId,
                inboundReservation?.ExternalCheckinId,
                inboundReservation?.Status);
        }
    }
}
