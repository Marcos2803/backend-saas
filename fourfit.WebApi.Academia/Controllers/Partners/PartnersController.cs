using fourfit.Core.Auth.Contracts;
using fourfit.Core.Auth.Exceptions;
using fourfit.Core.Auth.Operational;
using fourfit.Core.Partners;
using fourfit.Core.Partners.Contracts;
using fourfit.Domain.Entities.Partners;
using fourfit.Domain.Enumerables;
using fourfit.Domain.Intefaces;
using fourfit.WebApi.Academia.ViewModels.Partners;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace fourfit.WebApi.Academia.Controllers.Partners
{
    [Route("api/v1/[controller]")]
    [ApiController]
    [Authorize]
    public class PartnersController : ControllerBase
    {
        private static readonly string[] PartnerAdminRoles =
        {
            "ADMIN_SISTEMA",
            "ADMINISTRADOR_EMPRESA",
            "ADMINISTRADOR_ACADEMIA",
            "ADMIN_EMPRESA",
            "MANAGER",
            "POWERUSER"
        };

        private readonly IUnitOfWork _unitOfWork;
        private readonly IPartnerProviderFactory _partnerProviderFactory;
        private readonly IPartnerClassSyncService _partnerClassSyncService;
        private readonly IOperationalContextService _operationalContextService;
        private readonly IWellhubEligibilityService _wellhubEligibilityService;
        private readonly IPartnerOperationalDecisionService _partnerOperationalDecisionService;

        public PartnersController(
            IUnitOfWork unitOfWork,
            IPartnerProviderFactory partnerProviderFactory,
            IPartnerClassSyncService partnerClassSyncService,
            IOperationalContextService operationalContextService,
            IWellhubEligibilityService wellhubEligibilityService,
            IPartnerOperationalDecisionService partnerOperationalDecisionService)
        {
            _unitOfWork = unitOfWork;
            _partnerProviderFactory = partnerProviderFactory;
            _partnerClassSyncService = partnerClassSyncService;
            _operationalContextService = operationalContextService;
            _wellhubEligibilityService = wellhubEligibilityService;
            _partnerOperationalDecisionService = partnerOperationalDecisionService;
        }

        [HttpGet("Configs")]
        public async Task<IActionResult> ObterConfigs()
        {
            try
            {
                var operationalContext = await RequirePartnerAdministrationContextAsync();
                var configs = await _unitOfWork.PartnerIntegrationConfigRepository.BuscarPorContextoAsync(
                    operationalContext.ActiveEmpresaId,
                    operationalContext.ActiveEstabelecimentoId);

                return Ok(configs.Select(ToViewModel));
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
        }

        [HttpGet("Configs/{id:long}")]
        public async Task<IActionResult> ObterConfig(long id)
        {
            try
            {
                var operationalContext = await RequirePartnerAdministrationContextAsync();
                var config = await _unitOfWork.PartnerIntegrationConfigRepository.BuscarPorIdNoContextoAsync(
                    id,
                    operationalContext.ActiveEmpresaId,
                    operationalContext.ActiveEstabelecimentoId);

                if (config == null)
                {
                    return NotFound(new { message = "Configuracao de parceiro nao encontrada." });
                }

                return Ok(ToViewModel(config));
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
        }

        [HttpPost("Configs")]
        public async Task<IActionResult> CadastrarConfig([FromBody] PartnerIntegrationConfigViewModel model)
        {
            try
            {
                if (model == null)
                {
                    return BadRequest(new { message = "Dados da configuracao sao obrigatorios." });
                }

                if (model.Provider == PartnerProviderType.Unknown)
                {
                    return BadRequest(new { message = "O provider informado e invalido." });
                }

                if (model.Environment == PartnerEnvironmentType.Unknown)
                {
                    return BadRequest(new { message = "O ambiente informado e invalido." });
                }

                var operationalContext = await RequirePartnerAdministrationContextAsync();
                var configsExistentes = await _unitOfWork.PartnerIntegrationConfigRepository.BuscarPorContextoAsync(
                    operationalContext.ActiveEmpresaId,
                    operationalContext.ActiveEstabelecimentoId);

                if (configsExistentes.Any(x =>
                        x.Provider == model.Provider &&
                        x.Environment == model.Environment))
                {
                    return Conflict(new
                    {
                        message = "Ja existe uma configuracao desse provider e ambiente para a unidade ativa."
                    });
                }

                if (model.Enabled && configsExistentes.Any(x => x.Provider == model.Provider && x.Enabled))
                {
                    return Conflict(new
                    {
                        message = "Ja existe uma configuracao ativa desse provider para a unidade. Desative a atual antes de ativar outro ambiente."
                    });
                }

                var entity = new PartnerIntegrationConfig
                {
                    CreatedAt = DateTime.UtcNow
                };

                var normalizedModel = NormalizeConfigForProvider(model);

                entity.AtualizarDados(
                    operationalContext.ActiveEmpresaId,
                    operationalContext.ActiveEstabelecimentoId,
                    normalizedModel.Provider,
                    normalizedModel.Environment,
                    normalizedModel.Enabled,
                    normalizedModel.ExternalPlaceId,
                    NormalizeNonSensitiveValue(normalizedModel.PartnerApiKey),
                    NormalizeNonSensitiveValue(normalizedModel.PlaceApiKey),
                    NormalizeNonSensitiveValue(normalizedModel.ClientId),
                    NormalizeNonSensitiveValue(normalizedModel.ClientSecret),
                    NormalizeNonSensitiveValue(normalizedModel.WebhookSecret),
                    normalizedModel.HasSlotConfirmation,
                    normalizedModel.Timezone,
                    normalizedModel.SyncClasses,
                    normalizedModel.SyncReservations,
                    normalizedModel.SyncCheckins);

                await _unitOfWork.PartnerIntegrationConfigRepository.Cadastrar(entity);

                return Ok(new
                {
                    message = "Configuracao de parceiro cadastrada com sucesso.",
                    data = new { entity.Id }
                });
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
        }

        [HttpPut("Configs/{id:long}")]
        public async Task<IActionResult> AtualizarConfig(long id, [FromBody] PartnerIntegrationConfigViewModel model)
        {
            try
            {
                if (model == null)
                {
                    return BadRequest(new { message = "Dados da configuracao sao obrigatorios." });
                }

                if (model.Provider == PartnerProviderType.Unknown)
                {
                    return BadRequest(new { message = "O provider informado e invalido." });
                }

                if (model.Environment == PartnerEnvironmentType.Unknown)
                {
                    return BadRequest(new { message = "O ambiente informado e invalido." });
                }

                var operationalContext = await RequirePartnerAdministrationContextAsync();
                var entity = await _unitOfWork.PartnerIntegrationConfigRepository.BuscarPorIdNoContextoAsync(
                    id,
                    operationalContext.ActiveEmpresaId,
                    operationalContext.ActiveEstabelecimentoId);

                if (entity == null)
                {
                    return NotFound(new { message = "Configuracao de parceiro nao encontrada." });
                }

                var configsExistentes = await _unitOfWork.PartnerIntegrationConfigRepository.BuscarPorContextoAsync(
                    operationalContext.ActiveEmpresaId,
                    operationalContext.ActiveEstabelecimentoId);

                if (configsExistentes.Any(x =>
                        x.Id != id &&
                        x.Provider == model.Provider &&
                        x.Environment == model.Environment))
                {
                    return Conflict(new
                    {
                        message = "Ja existe outra configuracao desse provider e ambiente para a unidade ativa."
                    });
                }

                if (model.Enabled &&
                    configsExistentes.Any(x => x.Id != id && x.Provider == model.Provider && x.Enabled))
                {
                    return Conflict(new
                    {
                        message = "Ja existe outra configuracao ativa desse provider para a unidade. Desative a atual antes de ativar outro ambiente."
                    });
                }

                var providerChanged = entity.Provider != model.Provider;
                var normalizedModel = NormalizeConfigForProvider(model);

                entity.AtualizarDados(
                    operationalContext.ActiveEmpresaId,
                    operationalContext.ActiveEstabelecimentoId,
                    normalizedModel.Provider,
                    normalizedModel.Environment,
                    normalizedModel.Enabled,
                    normalizedModel.ExternalPlaceId,
                    normalizedModel.Provider == PartnerProviderType.Wellhub
                        ? NormalizeNonSensitiveValue(normalizedModel.PartnerApiKey)
                        : providerChanged
                        ? NormalizeNonSensitiveValue(normalizedModel.PartnerApiKey)
                        : ResolveUpdatedSecret(entity.PartnerApiKey, model.PartnerApiKey),
                    normalizedModel.Provider == PartnerProviderType.Wellhub
                        ? NormalizeNonSensitiveValue(normalizedModel.PlaceApiKey)
                        : providerChanged
                        ? NormalizeNonSensitiveValue(normalizedModel.PlaceApiKey)
                        : ResolveUpdatedSecret(entity.PlaceApiKey, model.PlaceApiKey),
                    providerChanged
                        ? NormalizeNonSensitiveValue(normalizedModel.ClientId)
                        : ResolveUpdatedSecret(entity.ClientId, model.ClientId),
                    providerChanged
                        ? NormalizeNonSensitiveValue(normalizedModel.ClientSecret)
                        : ResolveUpdatedSecret(entity.ClientSecret, model.ClientSecret),
                    providerChanged
                        ? NormalizeNonSensitiveValue(normalizedModel.WebhookSecret)
                        : ResolveUpdatedSecret(entity.WebhookSecret, model.WebhookSecret),
                    normalizedModel.HasSlotConfirmation,
                    normalizedModel.Timezone,
                    normalizedModel.SyncClasses,
                    normalizedModel.SyncReservations,
                    normalizedModel.SyncCheckins);

                await _unitOfWork.PartnerIntegrationConfigRepository.Atualizar(entity);
                await _unitOfWork.CommitAsync();

                return Ok(new
                {
                    message = "Configuracao de parceiro atualizada com sucesso.",
                    data = ToViewModel(entity)
                });
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
        }

        [HttpPost("Configs/{id:long}/TestConnection")]
        public async Task<IActionResult> TestarConexao(long id)
        {
            try
            {
                var operationalContext = await RequirePartnerAdministrationContextAsync();
                var config = await _unitOfWork.PartnerIntegrationConfigRepository.BuscarPorIdNoContextoAsync(
                    id,
                    operationalContext.ActiveEmpresaId,
                    operationalContext.ActiveEstabelecimentoId);

                if (config == null)
                {
                    return NotFound(new { message = "Configuracao de parceiro nao encontrada." });
                }

                var result = await SafeTestConnectionAsync(config);
                return Ok(result);
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
        }

        [HttpGet("Configs/{id:long}/Health")]
        public async Task<IActionResult> ObterHealthDaConfig(long id)
        {
            try
            {
                var operationalContext = await RequirePartnerAdministrationContextAsync();
                var config = await _unitOfWork.PartnerIntegrationConfigRepository.BuscarPorIdNoContextoAsync(
                    id,
                    operationalContext.ActiveEmpresaId,
                    operationalContext.ActiveEstabelecimentoId);

                if (config == null)
                {
                    return NotFound(new { message = "Configuracao de parceiro nao encontrada." });
                }

                return Ok(await BuildHealthAsync(config));
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
        }

        [HttpPost("Configs/{id:long}/Wellhub/Eligibility")]
        public async Task<IActionResult> ConsultarWellhubEligibility(
            long id,
            [FromBody] WellhubEligibilityLookupRequestViewModel model)
        {
            try
            {
                if (model == null || string.IsNullOrWhiteSpace(model.Identifier))
                {
                    return BadRequest(new
                    {
                        message = "Informe um identificador valido para consultar o eligibility."
                    });
                }

                var operationalContext = await RequirePartnerAdministrationContextAsync();
                var config = await _unitOfWork.PartnerIntegrationConfigRepository.BuscarPorIdNoContextoAsync(
                    id,
                    operationalContext.ActiveEmpresaId,
                    operationalContext.ActiveEstabelecimentoId);

                if (config == null)
                {
                    return NotFound(new { message = "Configuracao de parceiro nao encontrada." });
                }

                if (config.Provider != PartnerProviderType.Wellhub)
                {
                    return BadRequest(new
                    {
                        message = "A consulta de eligibility so esta disponivel para configuracoes Wellhub."
                    });
                }

                var externalLookup = await _wellhubEligibilityService.LookupAsync(config, model.Identifier);
                var officialDecision = await _partnerOperationalDecisionService.EvaluateWellhubEligibilityAsync(
                    config,
                    model.Identifier,
                    externalLookup);

                await _unitOfWork.CommitAsync();

                return Ok(new WellhubEligibilityLookupResultDto
                {
                    Success = externalLookup.Success,
                    Provider = externalLookup.Provider,
                    Environment = externalLookup.Environment,
                    Identifier = externalLookup.Identifier,
                    Eligible = externalLookup.Eligible,
                    StatusCode = externalLookup.StatusCode,
                    Message = externalLookup.Message,
                    RawPayload = externalLookup.RawPayload,
                    OfficialDecisionResolved = officialDecision.Permitido.HasValue || !string.IsNullOrWhiteSpace(officialDecision.Codigo),
                    OfficialPermitido = officialDecision.Permitido,
                    OfficialCodigo = officialDecision.Codigo,
                    OfficialMensagem = officialDecision.Mensagem,
                    OfficialMotivos = officialDecision.Motivos
                        .Select(x => x.Codigo ?? x.Mensagem)
                        .Where(x => !string.IsNullOrWhiteSpace(x))
                        .Cast<string>()
                        .ToArray(),
                    OfficialContratoAlunoId = officialDecision.ElegibilidadeOperacional?.ContratoAlunoId,
                    OfficialMensalidadeContratoBloqueanteId =
                        officialDecision.ElegibilidadeOperacional?.MensalidadeContratoBloqueanteId,
                    OfficialContratoOperacionalFonte =
                        officialDecision.ElegibilidadeOperacional?.ContratoOperacionalFonte,
                    OfficialFinanceiroOperacionalFonte =
                        officialDecision.ElegibilidadeOperacional?.FinanceiroOperacionalFonte,
                    ResolutionStrategy = officialDecision.ResolutionStrategy,
                    DivergesFromOfficialDecision =
                        externalLookup.Eligible.HasValue && officialDecision.Permitido.HasValue
                            ? externalLookup.Eligible.Value != officialDecision.Permitido.Value
                            : null,
                    PartnerOperationLogId = officialDecision.OperationLogId,
                    CheckedAtUtc = externalLookup.CheckedAtUtc
                });
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
        }

        [HttpGet("Operations")]
        public async Task<IActionResult> ObterOperacoes(
            [FromQuery] PartnerProviderType? provider = null,
            [FromQuery] long? configId = null,
            [FromQuery] int? estabelecimentoId = null,
            [FromQuery] PartnerOperationDecisionType? decisionType = null,
            [FromQuery] int take = 50)
        {
            try
            {
                var operationalContext = await RequirePartnerAdministrationContextAsync(estabelecimentoId);
                long? normalizedConfigId = null;

                if (configId.HasValue)
                {
                    var config = await _unitOfWork.PartnerIntegrationConfigRepository.BuscarPorIdNoContextoAsync(
                        configId.Value,
                        operationalContext.ActiveEmpresaId,
                        operationalContext.ActiveEstabelecimentoId);

                    if (config == null)
                    {
                        return NotFound(new { message = "Configuracao de parceiro nao encontrada." });
                    }

                    normalizedConfigId = config.Id;
                }

                var items = await _unitOfWork.PartnerOperationLogRepository.BuscarTodosAsync(
                    provider,
                    normalizedConfigId,
                    operationalContext.ActiveEstabelecimentoId,
                    decisionType,
                    Math.Clamp(take, 1, 200));

                return Ok(items.Select(ToOperationViewModel));
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
        }

        [HttpGet("Operations/{id:long}")]
        public async Task<IActionResult> ObterOperacao(long id)
        {
            try
            {
                var operationalContext = await RequirePartnerAdministrationContextAsync();
                var item = await _unitOfWork.PartnerOperationLogRepository.BuscarPorIdAsync(id);
                if (item == null || item.EstabelecimentoId != operationalContext.ActiveEstabelecimentoId)
                {
                    return NotFound(new { message = "Operacao de parceiro nao encontrada." });
                }

                return Ok(ToOperationViewModel(item));
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
        }

        [HttpPost("Sync/Turmas/{turmaId:long}")]
        public async Task<IActionResult> SincronizarTurma(long turmaId, [FromQuery] PartnerProviderType provider)
        {
            try
            {
                if (provider == PartnerProviderType.Unknown)
                {
                    return BadRequest(new { message = "O provider informado e invalido." });
                }

                var operationalContext = await RequirePartnerSyncContextAsync();
                var turma = await _unitOfWork.TurmaAulaRepository.BuscarPorIdAsync(turmaId);
                if (turma == null)
                {
                    return NotFound(new { message = "Turma nao encontrada." });
                }

                if (turma.EstabelecimentoId != operationalContext.ActiveEstabelecimentoId)
                {
                    return NotFound(new { message = "Turma nao encontrada no contexto ativo." });
                }

                var result = await _partnerClassSyncService.SyncTurmaAsync(turmaId, provider);
                return Ok(result);
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
        }

        [HttpGet("Health")]
        public async Task<IActionResult> ObterHealth([FromQuery] int? estabelecimentoId = null)
        {
            try
            {
                var operationalContext = await RequirePartnerAdministrationContextAsync(estabelecimentoId);
                var configs = await _unitOfWork.PartnerIntegrationConfigRepository.BuscarPorContextoAsync(
                    operationalContext.ActiveEmpresaId,
                    operationalContext.ActiveEstabelecimentoId);
                var results = new List<PartnerIntegrationHealthDto>();

                foreach (var config in configs)
                {
                    results.Add(await BuildHealthAsync(config));
                }

                return Ok(results);
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
        }

        [HttpGet("Webhooks")]
        public async Task<IActionResult> ObterWebhooks(
            [FromQuery] PartnerProviderType? provider = null,
            [FromQuery] long? configId = null,
            [FromQuery] int? estabelecimentoId = null,
            [FromQuery] bool? processed = null,
            [FromQuery] int take = 50)
        {
            try
            {
                var operationalContext = await RequirePartnerAdministrationContextAsync(estabelecimentoId);
                long? normalizedConfigId = null;

                if (configId.HasValue)
                {
                    var config = await _unitOfWork.PartnerIntegrationConfigRepository.BuscarPorIdNoContextoAsync(
                        configId.Value,
                        operationalContext.ActiveEmpresaId,
                        operationalContext.ActiveEstabelecimentoId);

                    if (config == null)
                    {
                        return NotFound(new { message = "Configuracao de parceiro nao encontrada." });
                    }

                    normalizedConfigId = config.Id;
                }

                var items = await _unitOfWork.PartnerWebhookLogRepository.BuscarTodosAsync(
                    provider,
                    normalizedConfigId,
                    operationalContext.ActiveEstabelecimentoId,
                    processed,
                    Math.Clamp(take, 1, 200));

                return Ok(items.Select(x => new
                {
                    x.Id,
                    x.Provider,
                    x.ConfigId,
                    x.EstabelecimentoId,
                    x.EventType,
                    x.ExternalEventId,
                    x.IdempotencyKey,
                    x.Processed,
                    x.ProcessedAt,
                    x.ErrorMessage,
                    x.CreatedAt
                }));
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
        }

        [HttpGet("Webhooks/{id:long}")]
        public async Task<IActionResult> ObterWebhook(long id)
        {
            try
            {
                var operationalContext = await RequirePartnerAdministrationContextAsync();
                var item = await _unitOfWork.PartnerWebhookLogRepository.BuscarPorIdAsync(id);
                if (item == null || item.EstabelecimentoId != operationalContext.ActiveEstabelecimentoId)
                {
                    return NotFound(new { message = "Webhook nao encontrado." });
                }

                var operations = await _unitOfWork.PartnerOperationLogRepository.BuscarPorWebhookAsync(id);

                return Ok(new
                {
                    item.Id,
                    item.Provider,
                    item.ConfigId,
                    item.EstabelecimentoId,
                    item.EventType,
                    item.ExternalEventId,
                    item.IdempotencyKey,
                    item.Processed,
                    item.ProcessedAt,
                    item.ErrorMessage,
                    item.Payload,
                    item.CreatedAt,
                    operations = operations.Select(ToOperationViewModel)
                });
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
        }

        [HttpPost("Webhooks/{id:long}/Reprocess")]
        public async Task<IActionResult> ReprocessarWebhook(long id, [FromServices] IPartnerWebhookProcessor webhookProcessor)
        {
            try
            {
                var operationalContext = await RequirePartnerAdministrationContextAsync();
                var item = await _unitOfWork.PartnerWebhookLogRepository.BuscarPorIdAsync(id);
                if (item == null || item.EstabelecimentoId != operationalContext.ActiveEstabelecimentoId)
                {
                    return NotFound(new { message = "Webhook nao encontrado para reprocessamento." });
                }

                await webhookProcessor.ReprocessAsync(id);

                item = await _unitOfWork.PartnerWebhookLogRepository.BuscarPorIdAsync(id);
                return Ok(new
                {
                    message = "Webhook reprocessado com sucesso.",
                    data = item == null
                        ? null
                        : new
                        {
                            item.Id,
                            item.Provider,
                            item.EventType,
                            item.Processed,
                            item.ProcessedAt,
                            item.ErrorMessage
                        }
                });
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("nao encontrado", StringComparison.OrdinalIgnoreCase))
            {
                return NotFound(new
                {
                    message = "Webhook nao encontrado para reprocessamento.",
                    detail = ex.Message
                });
            }
            catch (NotSupportedException ex)
            {
                return StatusCode(StatusCodes.Status501NotImplemented, new
                {
                    message = "O provider deste webhook ainda nao possui reprocessamento implementado.",
                    detail = ex.Message
                });
            }
            catch (Exception ex)
            {
                return Conflict(new
                {
                    message = "O webhook nao pode ser reprocessado com sucesso.",
                    detail = ex.Message
                });
            }
        }

        private async Task<PartnerIntegrationHealthDto> BuildHealthAsync(PartnerIntegrationConfig config)
        {
            var providerLogs = await _unitOfWork.PartnerWebhookLogRepository.BuscarTodosAsync(
                config.Provider,
                config.Id,
                config.EstabelecimentoId,
                take: 200);
            var connectionResult = await SafeTestConnectionAsync(config);

            return new PartnerIntegrationHealthDto
            {
                ConfigId = config.Id,
                Provider = config.Provider,
                Environment = config.Environment,
                EstabelecimentoId = config.EstabelecimentoId,
                Enabled = config.Enabled,
                SyncClasses = config.SyncClasses,
                SyncReservations = config.SyncReservations,
                SyncCheckins = config.SyncCheckins,
                ConnectionOk = connectionResult.Success,
                Message = connectionResult.Message,
                PendingWebhookCount = providerLogs.Count(x => !x.Processed && string.IsNullOrWhiteSpace(x.ErrorMessage)),
                FailedWebhookCount = providerLogs.Count(x => !string.IsNullOrWhiteSpace(x.ErrorMessage)),
                LastWebhookAtUtc = providerLogs
                    .OrderByDescending(x => x.CreatedAt)
                    .Select(x => (DateTime?)x.CreatedAt)
                    .FirstOrDefault()
            };
        }

        private async Task<PartnerConnectionTestResultDto> SafeTestConnectionAsync(PartnerIntegrationConfig config)
        {
            try
            {
                var provider = _partnerProviderFactory.Resolve(config.Provider);
                return await provider.TestConnectionAsync(config);
            }
            catch (NotSupportedException ex)
            {
                return new PartnerConnectionTestResultDto
                {
                    Success = false,
                    Message = ex.Message
                };
            }
            catch (InvalidOperationException ex)
            {
                return new PartnerConnectionTestResultDto
                {
                    Success = false,
                    Message = ex.Message
                };
            }
            catch (Exception ex)
            {
                return new PartnerConnectionTestResultDto
                {
                    Success = false,
                    Message = $"Falha ao testar conexao do provider: {ex.Message}"
                };
            }
        }

        private async Task<OperationalContextSnapshotDto> RequirePartnerAdministrationContextAsync(
            int? estabelecimentoId = null)
        {
            var operationalContext = await _operationalContextService.RequireActiveAsync(
                estabelecimentoId: estabelecimentoId);

            if (CanManagePartnerAdministration(operationalContext))
            {
                return operationalContext;
            }

            throw new AuthException(
                AuthErrorCodes.ScopeForbidden,
                "O usuario autenticado nao possui permissao para administrar integracoes de parceiros.");
        }

        private async Task<OperationalContextSnapshotDto> RequirePartnerSyncContextAsync()
        {
            var operationalContext = await _operationalContextService.RequireActiveAsync();

            if (CanManagePartnerAdministration(operationalContext) ||
                HasScope(operationalContext.Scopes, "unit.turmas.write"))
            {
                return operationalContext;
            }

            throw new AuthException(
                AuthErrorCodes.ScopeForbidden,
                "O usuario autenticado nao possui permissao para sincronizar turmas com parceiros.");
        }

        private static bool CanManagePartnerAdministration(OperationalContextSnapshotDto operationalContext)
        {
            return PartnerAdminRoles.Any(operationalContext.Session.HasRole);
        }

        private static bool HasScope(IEnumerable<string> scopes, string expectedScope)
        {
            return scopes.Any(scope =>
                string.Equals(scope, expectedScope, StringComparison.OrdinalIgnoreCase));
        }

        private static PartnerIntegrationConfigViewModel ToViewModel(PartnerIntegrationConfig config)
        {
            return new PartnerIntegrationConfigViewModel
            {
                Id = config.Id,
                EmpresaId = config.EmpresaId,
                EstabelecimentoId = config.EstabelecimentoId,
                Provider = config.Provider,
                Environment = config.Environment,
                Enabled = config.Enabled,
                ExternalPlaceId = config.ExternalPlaceId,
                PartnerApiKey = null,
                PlaceApiKey = null,
                ClientId = config.ClientId,
                ClientSecret = null,
                WebhookSecret = null,
                HasSlotConfirmation = config.HasSlotConfirmation,
                Timezone = config.Timezone,
                SyncClasses = config.SyncClasses,
                SyncReservations = config.SyncReservations,
                SyncCheckins = config.SyncCheckins,
                HasPartnerApiKey = !string.IsNullOrWhiteSpace(config.PartnerApiKey),
                HasPlaceApiKey = !string.IsNullOrWhiteSpace(config.PlaceApiKey),
                HasClientSecret = !string.IsNullOrWhiteSpace(config.ClientSecret),
                HasWebhookSecret = !string.IsNullOrWhiteSpace(config.WebhookSecret)
            };
        }

        private static object ToOperationViewModel(PartnerOperationLog operation)
        {
            return new
            {
                operation.Id,
                operation.Provider,
                operation.ConfigId,
                operation.WebhookLogId,
                operation.EmpresaId,
                operation.EstabelecimentoId,
                operation.OperationType,
                operation.DecisionType,
                operation.ClienteAcademiaId,
                operation.TurmaAulaId,
                operation.ReservaAulaId,
                operation.CheckinId,
                operation.ExternalMemberId,
                operation.ExternalOccurrenceId,
                operation.ExternalReservationId,
                operation.ExternalCheckinId,
                operation.ExternalStatus,
                operation.PartnerEligibilityEligible,
                operation.ResolutionStrategy,
                operation.Codigo,
                operation.Mensagem,
                operation.MotivosSnapshot,
                operation.ContratoAlunoId,
                operation.MensalidadeContratoBloqueanteId,
                operation.ContratoOperacionalFonte,
                operation.FinanceiroOperacionalFonte,
                operation.CreatedAt
            };
        }

        private static PartnerIntegrationConfigViewModel NormalizeConfigForProvider(
            PartnerIntegrationConfigViewModel model)
        {
            if (model.Provider != PartnerProviderType.Wellhub)
            {
                return model;
            }

            model.PartnerApiKey = null;
            model.PlaceApiKey = null;
            model.HasSlotConfirmation = false;
            model.SyncClasses = false;
            model.SyncReservations = false;
            model.SyncCheckins = false;

            return model;
        }

        private static string? ResolveUpdatedSecret(string? currentValue, string? incomingValue)
        {
            if (incomingValue == null)
            {
                return currentValue;
            }

            return NormalizeNonSensitiveValue(incomingValue);
        }

        private static string? NormalizeNonSensitiveValue(string? value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? null
                : value.Trim();
        }
    }
}
