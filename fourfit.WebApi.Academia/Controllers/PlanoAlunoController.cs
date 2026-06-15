using fourfit.Core.Auth.Contracts;
using fourfit.Core.Auth.Exceptions;
using fourfit.Core.Auth.Operational;
using fourfit.Core.Contratos;
using fourfit.Core.Contratos.Contracts;
using fourfit.Domain.Entities;
using fourfit.Domain.Auth.Session;
using fourfit.Domain.Entities.Account;
using fourfit.Domain.Enumerables;
using fourfit.Domain.Intefaces;
using fourfit.Core.Financeiro;
using fourfit.Core.Financeiro.Contracts;
using fourfit.Core.LegacyCompatibility;
using fourfit.WebApi.Academia.ViewModels.Planos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace fourfit.WebApi.Academia.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    [Authorize]
    public class PlanoAlunoController : ControllerBase
    {
        private readonly ILogger<PlanoAlunoController> _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogsErrorRepository _logsErrorRepository;
        private readonly IFinanceiroContaReceberService _financeiroContaReceberService;
        private readonly IContratoAlunoApplicationService _contratoAlunoApplicationService;
        private readonly IOperationalContextService _operationalContextService;
        private readonly ICurrentSessionContextAccessor _currentSessionContextAccessor;
        private readonly IOptionsMonitor<LegacyCompatibilityOptions> _legacyCompatibilityOptions;
        private readonly ILegacyCompatibilityInstrumentation _legacyCompatibilityInstrumentation;

        public PlanoAlunoController(
            ILogger<PlanoAlunoController> logger,
            IUnitOfWork unitOfWork,
            ILogsErrorRepository logsErrorRepository,
            IFinanceiroContaReceberService financeiroContaReceberService,
            IContratoAlunoApplicationService contratoAlunoApplicationService,
            IOperationalContextService operationalContextService,
            ICurrentSessionContextAccessor currentSessionContextAccessor,
            IOptionsMonitor<LegacyCompatibilityOptions> legacyCompatibilityOptions,
            ILegacyCompatibilityInstrumentation legacyCompatibilityInstrumentation)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _logsErrorRepository = logsErrorRepository;
            _financeiroContaReceberService = financeiroContaReceberService;
            _contratoAlunoApplicationService = contratoAlunoApplicationService;
            _operationalContextService = operationalContextService;
            _currentSessionContextAccessor = currentSessionContextAccessor;
            _legacyCompatibilityOptions = legacyCompatibilityOptions;
            _legacyCompatibilityInstrumentation = legacyCompatibilityInstrumentation;
        }

        [HttpGet("ObterPorCliente/{clienteId:long}")]
        public async Task<IActionResult> ObterPorCliente(long clienteId)
        {
            try
            {
                var operationalContext = await _operationalContextService.RequireScopeAsync("unit.clients.read");

                if (clienteId <= 0)
                    return BadRequest(new { message = "Cliente invalido." });

                var cliente = await _unitOfWork.ClientesAcademiaRepository.BuscarPorIdAsync(clienteId);
                if (cliente == null)
                    return NotFound(new { message = "Cliente da academia nao encontrado." });

                EnsureClienteNoContextoAtivo(cliente, operationalContext);

                var planos = await _unitOfWork.PlanoAlunoRepository.BuscarPorClienteAsync(clienteId);
                return Ok(planos.Select(MapPlanoAluno));
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao listar planos do aluno.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        [HttpGet("ObterPlanoAtualPorUsuario")]
        public async Task<IActionResult> ObterPlanoAtualPorUsuario([FromQuery] string? userId, [FromQuery] string? email)
        {
            try
            {
                var currentSession = _currentSessionContextAccessor.GetCurrent();
                var selfServiceRequest = IsSelfServiceRequest(userId, email);
                var currentPlanReadEnabled = _legacyCompatibilityOptions.CurrentValue.PlanoAlunoCurrentPlanReadEnabled;
                ApplyLegacyCompatibilityHeaders(
                    "PlanoAluno.ObterPlanoAtualPorUsuario",
                    currentPlanReadEnabled ? "compatibility-on" : "disabled",
                    LegacyCompatibilityOptions.PlanoAlunoCurrentPlanReadEnabledKey);
                _legacyCompatibilityInstrumentation.TrackPlanoAlunoCurrentPlanRead(
                    currentPlanReadEnabled,
                    selfServiceRequest,
                    currentSession.UserId,
                    currentSession.Email,
                    currentSession.ActiveEmpresaId,
                    currentSession.ActiveEstabelecimentoId);

                if (!currentPlanReadEnabled)
                {
                    return StatusCode(StatusCodes.Status410Gone, new
                    {
                        code = "LEGACY_CURRENT_PLAN_DISABLED",
                        message = "A leitura legada de currentPlan foi desativada. Utilize os endpoints oficiais do aluno.",
                        replacements = new[]
                        {
                            "/api/v1/AlunoContrato/MeuContrato",
                            "/api/v1/AlunoContrato/MinhaElegibilidade"
                        }
                    });
                }

                if (selfServiceRequest)
                {
                    return await ObterPlanoAtualUsuarioAutenticadoAsync(userId, email);
                }

                var operationalContext = await _operationalContextService.RequireScopeAsync("unit.clients.read");

                if (string.IsNullOrWhiteSpace(userId) && string.IsNullOrWhiteSpace(email))
                    return BadRequest(new { message = "UserId ou email sao obrigatorios." });

                var planoAtual = await _unitOfWork.PlanoAlunoRepository.BuscarPlanoAtualPorUsuarioAsync(userId, email);

                if (planoAtual == null)
                    return NotFound(new { message = "Plano ativo nao encontrado para este usuario." });

                EnsurePlanoNoContextoAtivo(planoAtual, operationalContext);

                return Ok(MapPlanoAluno(planoAtual));
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao buscar plano atual por usuario.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        [HttpPost("Vincular")]
        public async Task<IActionResult> Vincular([FromBody] PlanoAlunoViewModel model)
        {
            try
            {
                var operationalContext = await _operationalContextService.RequireScopeAsync("unit.clients.write");

                var validacao = await ValidarVinculoAsync(model, operationalContext);
                if (validacao != null)
                    return BadRequest(new { message = validacao });

                var resultado = await _unitOfWork.ExecuteInTransactionAsync(async () =>
                {
                    var cliente = await _unitOfWork.ClientesAcademiaRepository.BuscarPorIdAsync(model.ClienteAcademiaId)
                        ?? throw new InvalidOperationException("Cliente da academia nao encontrado.");
                    var plano = await _unitOfWork.PlanosAcademiaRepository.BuscarPorIdAsync(model.PlanoId)
                        ?? throw new InvalidOperationException("Plano nao encontrado.");

                    var statusPlano = ParseStatusPlano(model.StatusPlano) ?? StatusPlanoEnum.Ativo;
                    var tipoCobranca = ParseTipoCobranca(model.TipoCobranca) ?? TipoCobrancaEnum.Mensal;
                    var duracaoMeses = model.DuracaoMeses.GetValueOrDefault(plano.DuracaoMeses);
                    var dataInicio = model.DataInicio?.Date ?? DateTime.Today;
                    var compatibilidade = await _contratoAlunoApplicationService.CriarContratoAsync(new CriarContratoAlunoCompatibilidadeCommand
                    {
                        ClienteAcademiaId = model.ClienteAcademiaId,
                        EmpresaId = cliente.EmpresaId,
                        EstabelecimentoId = cliente.EstabelecimentoId,
                        PlanoId = model.PlanoId,
                        ValorPlano = model.ValorPlano ?? plano.ValorBase,
                        ValorMatricula = model.ValorMatricula ?? 0,
                        Desconto = model.Desconto ?? 0,
                        DataInicio = dataInicio,
                        StatusPlanoCompatibilidade = statusPlano,
                        TipoCobranca = tipoCobranca,
                        DuracaoMeses = duracaoMeses,
                        Observacao = model.Observacao ?? "Plano vinculado ao aluno.",
                        UsuarioResponsavelId = _currentSessionContextAccessor.GetCurrent().UserId
                    });

                    await _financeiroContaReceberService.GerarAdesaoAsync(new GerarContaReceberAdesaoCommand
                    {
                        ContratoAlunoId = compatibilidade.ContratoAlunoId,
                        EmpresaId = cliente.EmpresaId,
                        EstabelecimentoId = cliente.EstabelecimentoId,
                        ClienteAcademiaId = cliente.Id,
                        PlanoAlunoId = compatibilidade.PlanoAlunoId,
                        ValorPlano = model.ValorPlano ?? plano.ValorBase,
                        ValorMatricula = model.ValorMatricula ?? 0,
                        ValorDesconto = model.Desconto ?? 0,
                        DataCompetencia = dataInicio,
                        DataVencimento = dataInicio,
                        Observacao = model.Observacao
                    });

                    return new
                    {
                        id = compatibilidade.PlanoAlunoId,
                        clienteNome = cliente!.NomeCliente,
                        planoNome = plano.Nome
                    };
                });

                return Ok(new
                {
                    message = "Plano vinculado com sucesso.",
                    data = resultado
                });
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao vincular plano ao aluno.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        [HttpPost("AderirVisitante")]
        public async Task<IActionResult> AderirVisitante([FromBody] PlanoAlunoViewModel model)
        {
            try
            {
                if (model == null)
                    return BadRequest(new { message = "Dados da adesao sao obrigatorios." });

                var currentSession = _currentSessionContextAccessor.GetCurrent();
                if (!currentSession.IsAuthenticated || string.IsNullOrWhiteSpace(currentSession.UserId))
                {
                    return Unauthorized(new
                    {
                        code = "AUTH_SESSION_INVALID",
                        message = "Sessao invalida ou expirada."
                    });
                }

                if (!currentSession.HasRole("VISITANTE") &&
                    !string.Equals(currentSession.ActiveProfile, "VISITANTE", StringComparison.OrdinalIgnoreCase))
                {
                    return Forbid();
                }

                if (!IsCurrentUser(model.UserId, model.Email))
                    return Forbid();

                if (model.PlanoId <= 0 || model.EstabelecimentoId <= 0)
                    return BadRequest(new { message = "Plano e unidade sao obrigatorios." });

                var resolvedUserId = currentSession.UserId;
                var resolvedEmail = string.IsNullOrWhiteSpace(currentSession.Email)
                    ? model.Email?.Trim()
                    : currentSession.Email.Trim();

                if (string.IsNullOrWhiteSpace(resolvedEmail))
                    return BadRequest(new { message = "Nao foi possivel identificar o e-mail da sessao autenticada." });

                var usuario = await _unitOfWork.UsuariosRepository.FindUserById(resolvedUserId);
                if (usuario == null)
                    return NotFound(new { message = "Usuario nao encontrado." });

                var estabelecimento =
                    await _unitOfWork.EstabelecimentosRepository.BuscarEstabelecimentoPorIdEmpresa(model.EstabelecimentoId);
                if (estabelecimento == null)
                    return NotFound(new { message = "Unidade nao encontrada." });

                var plano = await _unitOfWork.PlanosAcademiaRepository.BuscarPorIdAsync(model.PlanoId);
                if (plano == null || !plano.Ativo)
                    return BadRequest(new { message = "Plano invalido ou inativo." });

                var resultado = await _unitOfWork.ExecuteInTransactionAsync(async () =>
                {
                    var cliente = await _unitOfWork.ClientesAcademiaRepository.BuscarPorUsuarioOuEmailAsync(
                        resolvedUserId,
                        resolvedEmail);

                    if (cliente == null)
                    {
                        var clienteSistemaId =
                            await ObterOuCriarClienteSistemaPorEmpresaAsync(estabelecimento.EmpresaId);

                        cliente = new ClientesAcademia
                        {
                            DataCadastro = DateTime.Now
                        };

                        var nomeCliente = string.Join(" ",
                            new[] { usuario.PrimeiroNome, usuario.UltimoNome }
                                .Where(x => !string.IsNullOrWhiteSpace(x))).Trim();

                        cliente.AtualizarDados(
                            string.IsNullOrWhiteSpace(nomeCliente) ? usuario.Email ?? "Novo cliente" : nomeCliente,
                            usuario.PhoneNumber ?? "Nao informado",
                            resolvedEmail,
                            usuario.Id,
                            estabelecimento.EmpresaId,
                            estabelecimento.EstabelecimentoId,
                            clienteSistemaId,
                            "Nao informado",
                            0,
                            "Nao informado",
                            "Nao informado",
                            "NA",
                            "Nao informado");

                        var clienteId = await _unitOfWork.BaseRepository<ClientesAcademia>().CadastrarComRetorno(cliente);
                        cliente.Id = clienteId;
                    }
                    else if (!string.Equals(cliente.UserId, usuario.Id, StringComparison.OrdinalIgnoreCase))
                    {
                        cliente.UserId = usuario.Id;
                        cliente.Email = usuario.Email;
                        await _unitOfWork.ClientesAcademiaRepository.Atualizar(cliente);
                        await _unitOfWork.CommitAsync();
                    }

                    var vinculoPayload = new PlanoAlunoViewModel
                    {
                        ClienteAcademiaId = cliente.Id,
                        PlanoId = model.PlanoId,
                        ValorPlano = model.ValorPlano,
                        ValorMatricula = model.ValorMatricula,
                        Desconto = model.Desconto,
                        DataInicio = model.DataInicio,
                        StatusPlano = string.IsNullOrWhiteSpace(model.StatusPlano) ? "Ativo" : model.StatusPlano,
                        TipoCobranca = string.IsNullOrWhiteSpace(model.TipoCobranca) ? "Mensal" : model.TipoCobranca,
                        DuracaoMeses = model.DuracaoMeses,
                        Observacao = string.IsNullOrWhiteSpace(model.Observacao)
                            ? "Adesao realizada pela area do visitante."
                            : model.Observacao
                    };

                    var validacao = await ValidarVinculoAsync(vinculoPayload);
                    if (validacao != null)
                        throw new InvalidOperationException(validacao);

                    var tipoCobranca = ParseTipoCobranca(vinculoPayload.TipoCobranca) ?? TipoCobrancaEnum.Mensal;
                    var duracaoMeses = vinculoPayload.DuracaoMeses.GetValueOrDefault(plano.DuracaoMeses);
                    var dataInicio = vinculoPayload.DataInicio?.Date ?? DateTime.Today;
                    var compatibilidade = await _contratoAlunoApplicationService.CriarContratoAsync(new CriarContratoAlunoCompatibilidadeCommand
                    {
                        ClienteAcademiaId = cliente.Id,
                        EmpresaId = cliente.EmpresaId,
                        EstabelecimentoId = cliente.EstabelecimentoId,
                        PlanoId = plano.Id,
                        ValorPlano = vinculoPayload.ValorPlano ?? plano.ValorBase,
                        ValorMatricula = vinculoPayload.ValorMatricula ?? 0,
                        Desconto = vinculoPayload.Desconto ?? 0,
                        DataInicio = dataInicio,
                        StatusPlanoCompatibilidade = StatusPlanoEnum.Ativo,
                        TipoCobranca = tipoCobranca,
                        DuracaoMeses = duracaoMeses,
                        Observacao = vinculoPayload.Observacao ?? "Plano aderido.",
                        UsuarioResponsavelId = _currentSessionContextAccessor.GetCurrent().UserId
                    });

                    await _financeiroContaReceberService.GerarAdesaoAsync(new GerarContaReceberAdesaoCommand
                    {
                        ContratoAlunoId = compatibilidade.ContratoAlunoId,
                        EmpresaId = cliente.EmpresaId,
                        EstabelecimentoId = cliente.EstabelecimentoId,
                        ClienteAcademiaId = cliente.Id,
                        PlanoAlunoId = compatibilidade.PlanoAlunoId,
                        ValorPlano = vinculoPayload.ValorPlano ?? plano.ValorBase,
                        ValorMatricula = vinculoPayload.ValorMatricula ?? 0,
                        ValorDesconto = vinculoPayload.Desconto ?? 0,
                        DataCompetencia = dataInicio,
                        DataVencimento = dataInicio,
                        Observacao = vinculoPayload.Observacao
                    });

                    var roles = await _unitOfWork.UsuariosRepository.GetRoles(usuario);

                    usuario.EmpresaId = estabelecimento.EmpresaId;
                    usuario.EstabelecimentoId = estabelecimento.EstabelecimentoId;

                    var resultadoAtualizacaoUsuario = await _unitOfWork.UsuariosRepository.UpdateUserAsync(usuario);
                    if (!resultadoAtualizacaoUsuario.Succeeded)
                    {
                        throw new InvalidOperationException(
                            resultadoAtualizacaoUsuario.Errors.FirstOrDefault()?.Description
                            ?? "Plano contratado, mas nao foi possivel sincronizar o contexto do usuario.");
                    }

                    if (!roles.Contains("CLIENTE_ACADEMIA"))
                    {
                        var resultadoRole = await _unitOfWork.UsuariosRepository.AddToRoleAsync(usuario, "CLIENTE_ACADEMIA");
                        if (!resultadoRole.Succeeded)
                        {
                            throw new InvalidOperationException(
                                "Plano contratado, mas nao foi possivel atualizar a permissao do usuario.");
                        }
                    }

                    return new
                    {
                        clienteAcademiaId = cliente.Id,
                        planoAlunoId = compatibilidade.PlanoAlunoId
                    };
                });

                return Ok(new
                {
                    message = "Plano adquirido com sucesso. Seu acesso de aluno foi liberado.",
                    data = resultado
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao aderir plano como visitante.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        // Legacy controlled endpoint kept only for transitional compatibility.
        [HttpPut("AtualizarStatus/{id:long}")]
        public async Task<IActionResult> AtualizarStatus(long id, [FromBody] PlanoAlunoViewModel model)
        {
            try
            {
                var currentSession = _currentSessionContextAccessor.GetCurrent();
                ApplyLegacyCompatibilityHeaders(
                    "PlanoAluno.AtualizarStatus",
                    "controlled-legacy",
                    null,
                    "candidate-retirement");
                _legacyCompatibilityInstrumentation.TrackPlanoAlunoStatusUpdate(
                    id,
                    model.StatusPlano,
                    model.Congelado,
                    currentSession.UserId,
                    currentSession.ActiveEmpresaId,
                    currentSession.ActiveEstabelecimentoId);

                var operationalContext = await _operationalContextService.RequireScopeAsync("unit.clients.write");

                if (id <= 0)
                    return BadRequest(new { message = "Plano do aluno invalido." });

                var planoAluno = await _unitOfWork.PlanoAlunoRepository.BuscarPorIdAsync(id);
                if (planoAluno == null)
                    return NotFound(new { message = "Plano do aluno nao encontrado." });

                EnsurePlanoNoContextoAtivo(planoAluno, operationalContext);

                var statusPlano = ParseStatusPlano(model.StatusPlano);
                if (statusPlano == null && !model.Congelado.HasValue)
                    return BadRequest(new { message = "Status do plano invalido." });

                await _unitOfWork.ExecuteInTransactionAsync(async () =>
                {
                    await _contratoAlunoApplicationService.AtualizarStatusViaPlanoAlunoAsync(planoAluno.Id, new AtualizarStatusContratoCompatibilidadeCommand
                    {
                        StatusPlanoCompatibilidade = statusPlano,
                        Congelado = model.Congelado,
                        MotivoCongelamento = model.MotivoCongelamento,
                        ObservacaoCongelamento = model.ObservacaoCongelamento,
                        DataFimCongelamento = model.DataFimCongelamento,
                        Observacao = model.Observacao ?? "Status do plano atualizado.",
                        UsuarioResponsavelId = _currentSessionContextAccessor.GetCurrent().UserId
                    });
                });

                return Ok(new { message = "Status do plano atualizado com sucesso." });
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao atualizar status do plano do aluno.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        private async Task<string?> ValidarVinculoAsync(
            PlanoAlunoViewModel model,
            OperationalContextSnapshotDto? operationalContext = null)
        {
            if (model == null)
                return "Dados do plano do aluno sao obrigatorios.";

            if (model.ClienteAcademiaId <= 0 || model.PlanoId <= 0)
                return "Cliente e plano sao obrigatorios.";

            var cliente = await _unitOfWork.ClientesAcademiaRepository.BuscarPorIdAsync(model.ClienteAcademiaId);
            if (cliente == null)
                return "Cliente da academia nao encontrado.";

            if (operationalContext != null)
            {
                EnsureClienteNoContextoAtivo(cliente, operationalContext);
            }

            var plano = await _unitOfWork.PlanosAcademiaRepository.BuscarPorIdAsync(model.PlanoId);
            if (plano == null)
                return "Plano nao encontrado.";

            if (!plano.Ativo)
                return "Nao e possivel vincular um plano inativo.";

            return null;
        }

        private async Task<IActionResult> ObterPlanoAtualUsuarioAutenticadoAsync(string? userId, string? email)
        {
            var currentSession = _currentSessionContextAccessor.GetCurrent();
            if (!currentSession.IsAuthenticated || string.IsNullOrWhiteSpace(currentSession.UserId))
            {
                return Unauthorized(new
                {
                    code = "AUTH_SESSION_INVALID",
                    message = "Sessao invalida ou expirada."
                });
            }

            var resolvedUserId = string.IsNullOrWhiteSpace(userId)
                ? currentSession.UserId
                : userId;
            var resolvedEmail = string.IsNullOrWhiteSpace(email)
                ? currentSession.Email
                : email;

            if (!IsCurrentUser(resolvedUserId, resolvedEmail))
                return Forbid();

            var operationalContext = await _operationalContextService.RequireScopeAsync("unit.plans.read");

            var cliente = await _unitOfWork.ClientesAcademiaRepository.BuscarPorUsuarioOuEmailNoContextoAsync(
                currentSession.UserId,
                currentSession.Email,
                operationalContext.ActiveEmpresaId,
                operationalContext.ActiveEstabelecimentoId);
            if (cliente == null)
            {
                var candidatos = await _unitOfWork.ClientesAcademiaRepository.BuscarTodosPorUsuarioOuEmailAsync(
                    currentSession.UserId,
                    currentSession.Email);

                if (candidatos.Count > 0)
                {
                    return StatusCode(StatusCodes.Status403Forbidden, new
                    {
                        code = AuthErrorCodes.NoContext,
                        message = "O aluno autenticado nao possui cadastro na unidade ativa da sessao."
                    });
                }

                return NotFound(new { message = "Plano ativo nao encontrado para este usuario no contexto ativo." });
            }

            var planoAtual = await _unitOfWork.PlanoAlunoRepository.BuscarPlanoAtualPorClienteAsync(cliente.Id);
            if (planoAtual == null)
                return NotFound(new { message = "Plano ativo nao encontrado para este usuario." });

            EnsurePlanoNoContextoAtivo(planoAtual, operationalContext);

            return Ok(MapPlanoAluno(planoAtual));
        }

        private void ApplyLegacyCompatibilityHeaders(
            string endpoint,
            string state,
            string? flagKey = null,
            string? lifecycle = null)
        {
            Response.Headers["X-FourFit-Legacy-Endpoint"] = endpoint;
            Response.Headers["X-FourFit-Legacy-State"] = state;

            if (!string.IsNullOrWhiteSpace(flagKey))
            {
                Response.Headers["X-FourFit-Legacy-Flag"] = flagKey;
            }

            if (!string.IsNullOrWhiteSpace(lifecycle))
            {
                Response.Headers["X-FourFit-Legacy-Lifecycle"] = lifecycle;
            }
        }

        private bool IsSelfServiceRequest(string? userId, string? email)
        {
            var currentSession = _currentSessionContextAccessor.GetCurrent();
            if (!currentSession.IsAuthenticated || string.IsNullOrWhiteSpace(currentSession.UserId))
                return false;

            if (string.IsNullOrWhiteSpace(userId) && string.IsNullOrWhiteSpace(email))
                return true;

            return IsCurrentUser(userId, email);
        }

        private bool IsCurrentUser(string? userId, string? email)
        {
            var currentSession = _currentSessionContextAccessor.GetCurrent();

            var matchesUserId =
                !string.IsNullOrWhiteSpace(userId) &&
                string.Equals(userId, currentSession.UserId, StringComparison.OrdinalIgnoreCase);

            var matchesEmail =
                !string.IsNullOrWhiteSpace(email) &&
                string.Equals(email, currentSession.Email, StringComparison.OrdinalIgnoreCase);

            return matchesUserId || matchesEmail;
        }

        private static void EnsureClienteNoContextoAtivo(
            ClientesAcademia cliente,
            OperationalContextSnapshotDto operationalContext)
        {
            if (cliente.EmpresaId != operationalContext.ActiveEmpresaId ||
                cliente.EstabelecimentoId != operationalContext.ActiveEstabelecimentoId)
            {
                throw new AuthException(
                    fourfit.Core.Auth.Contracts.AuthErrorCodes.NoContext,
                    "O cliente informado nao pertence a unidade ativa da sessao.");
            }
        }

        private static void EnsurePlanoNoContextoAtivo(
            PlanoAluno planoAluno,
            OperationalContextSnapshotDto operationalContext)
        {
            var cliente = planoAluno.AlunoAcademia;
            if (cliente == null)
            {
                throw new AuthException(
                    fourfit.Core.Auth.Contracts.AuthErrorCodes.NoContext,
                    "Nao foi possivel validar o contexto do plano informado.");
            }

            EnsureClienteNoContextoAtivo(cliente, operationalContext);
        }

        private static StatusPlanoEnum? ParseStatusPlano(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            return Enum.TryParse<StatusPlanoEnum>(value, true, out var result)
                ? result
                : null;
        }

        private static TipoCobrancaEnum? ParseTipoCobranca(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            return Enum.TryParse<TipoCobrancaEnum>(value, true, out var result)
                ? result
                : null;
        }

        private static object MapPlanoAluno(PlanoAluno planoAluno) => new
        {
            planoAluno.Id,
            clienteAcademiaId = planoAluno.AlunoAcademiaId,
            clienteNome = planoAluno.AlunoAcademia?.NomeCliente,
            planoId = planoAluno.PlanoId,
            planoNome = planoAluno.PlanosAcademia?.Nome,
            planoDescricao = planoAluno.PlanosAcademia?.Descricao,
            planoAluno.ValorPlano,
            planoAluno.ValorMatricula,
            planoAluno.Desconto,
            planoAluno.DataInicio,
            planoAluno.DataVencimento,
            statusPlano = planoAluno.StatusPlano.ToString(),
            tipoCobranca = planoAluno.TipoCobranca.ToString(),
            planoAluno.DuracaoMeses,
            acessoLivre = planoAluno.PlanosAcademia?.AcessoLivre ?? false,
            limiteAulasSemana = planoAluno.PlanosAcademia?.LimiteAulasSemana ?? 0
        };

        private async Task LogErroAsync(Exception ex, string contexto)
        {
            _logger.LogError(ex, contexto);
            await _logsErrorRepository.Register(new LogsError
            {
                DataLog = DateTime.Now,
                Message = ex.Message
            });
        }

        private async Task<long> ObterOuCriarClienteSistemaPorEmpresaAsync(int empresaId)
        {
            var empresa = await _unitOfWork.EmpresasRepository.BuscarPorId(empresaId);
            if (empresa == null)
                throw new InvalidOperationException("Empresa informada nao foi encontrada.");

            var clienteSistema =
                await _unitOfWork.ClientesSistemaRepository.BuscarPorEmpresaAsync(
                    empresa.CNPJ,
                    empresa.Email);

            if (clienteSistema == null)
            {
                var novoClienteSistema = new ClientesSistema
                {
                    NomeFantasia = empresa.RazaoSocial?.Trim(),
                    NomeProprietario = empresa.ProprietarioNome?.Trim(),
                    Email = empresa.Email?.Trim(),
                    Contato = empresa.Telefone?.Trim(),
                    Cnpj = empresa.CNPJ?.Trim(),
                    CnpjMask = empresa.CNPJ?.Trim(),
                    DataCadastro = DateTime.Now,
                    Ativo = empresa.Ativo ?? true,
                    QuantidadeFuncionarios = 0,
                };

                return await _unitOfWork.ClientesSistemaRepository.CadastrarComRetorno(
                    novoClienteSistema);
            }

            return clienteSistema.Id;
        }
    }
}
