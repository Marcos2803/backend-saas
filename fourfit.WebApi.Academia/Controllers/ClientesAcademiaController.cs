using fourfit.Core.Auth.Exceptions;
using fourfit.Core.Auth.Operational;
using fourfit.Domain.Auth.Session;
using fourfit.Domain.Entities;
using fourfit.Domain.Intefaces;
using fourfit.WebApi.Academia.ViewModels;
using fourfit.WebApi.Academia.ViewModels.ClientesAcademia;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace fourfit.WebApi.Academia.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    [Authorize]
    public class ClientesAcademiaController : ControllerBase
    {
        private readonly ILogger<ClientesAcademiaController> _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogsErrorRepository _logsErrorRepository;
        private readonly IOperationalContextService _operationalContextService;
        private readonly ICurrentSessionContextAccessor _currentSessionContextAccessor;

        public ClientesAcademiaController(
            ILogger<ClientesAcademiaController> logger,
            IUnitOfWork unitOfWork,
            ILogsErrorRepository logsErrorRepository,
            IOperationalContextService operationalContextService,
            ICurrentSessionContextAccessor currentSessionContextAccessor)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _logsErrorRepository = logsErrorRepository;
            _operationalContextService = operationalContextService;
            _currentSessionContextAccessor = currentSessionContextAccessor;
        }

        [HttpGet("ObterClientesAcademia")]
        public async Task<IActionResult> ObterClientesAcademia(
            [FromQuery] string? search,
            [FromQuery] int? empresaId,
            [FromQuery] int? estabelecimentoId)
        {
            try
            {
                var operationalContext =
                    await _operationalContextService.RequireScopeAsync(
                        "unit.clients.read",
                        empresaId,
                        estabelecimentoId);

                var incluirRegistrosLegadosDaEmpresa =
                    string.Equals(
                        operationalContext.ActiveProfile,
                        "ADMINISTRADOR_EMPRESA",
                        StringComparison.OrdinalIgnoreCase);

                var clientesAcademia =
                    await _unitOfWork.ClientesAcademiaRepository.BuscarTodosAsync(
                        search,
                        operationalContext.ActiveEmpresaId,
                        operationalContext.ActiveEstabelecimentoId,
                        incluirRegistrosLegadosDaEmpresa);
                return Ok(clientesAcademia.Select(MapClienteAcademia));
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao listar clientes da academia.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        [HttpGet("ObterPorUsuario")]
        public async Task<IActionResult> ObterPorUsuarioQuery(
            [FromQuery] string? userId,
            [FromQuery] string? email = null)
        {
            return await ObterPorUsuarioInternal(userId, email);
        }

        [HttpGet("Me")]
        public async Task<IActionResult> Me()
        {
            return await ObterAlunoAutenticadoAsync(null, null);
        }

        [HttpGet("ObterPorUsuario/{userId}")]
        public async Task<IActionResult> ObterPorUsuario(
            string userId,
            [FromQuery] string? email = null)
        {
            return await ObterPorUsuarioInternal(userId, email);
        }

        private async Task<IActionResult> ObterPorUsuarioInternal(string? userId, string? email)
        {
            try
            {
                if (IsSelfServiceAlunoRequest(userId, email))
                {
                    return await ObterAlunoAutenticadoAsync(userId, email);
                }

                var operationalContext =
                    await _operationalContextService.RequireScopeAsync("unit.clients.read");

                if (string.IsNullOrWhiteSpace(userId) && string.IsNullOrWhiteSpace(email))
                    return BadRequest(new { message = "Usuario invalido." });

                if (string.IsNullOrWhiteSpace(email) && !string.IsNullOrWhiteSpace(userId))
                {
                    var usuario = await _unitOfWork.UsuariosRepository.FindUserById(userId);
                    email = usuario?.Email;
                }

                var clienteAcademia =
                    await _unitOfWork.ClientesAcademiaRepository.BuscarPorUsuarioOuEmailAsync(userId, email);

                if (clienteAcademia == null)
                    return NotFound(new { message = "Cliente da academia nao encontrado para este usuario." });

                EnsureClienteNoContextoAtivo(clienteAcademia, operationalContext);

                if (!string.IsNullOrWhiteSpace(userId)
                    && !string.Equals(clienteAcademia.UserId, userId, StringComparison.OrdinalIgnoreCase))
                {
                    var usuarioJaVinculado =
                        await _unitOfWork.ClientesAcademiaRepository.ExisteVinculoUsuarioAsync(
                            userId,
                            clienteAcademia.Id);

                    if (!usuarioJaVinculado)
                    {
                        clienteAcademia.UserId = userId;
                        await _unitOfWork.ClientesAcademiaRepository.Atualizar(clienteAcademia);
                        await _unitOfWork.CommitAsync();
                    }
                }

                return Ok(MapClienteAcademia(clienteAcademia));
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao buscar cliente da academia por usuario.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        private async Task<IActionResult> ObterAlunoAutenticadoAsync(string? userId, string? email)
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
            {
                return Forbid();
            }

            var clienteAcademia =
                await _unitOfWork.ClientesAcademiaRepository.BuscarPorUsuarioOuEmailAsync(
                    currentSession.UserId,
                    currentSession.Email);

            if (clienteAcademia == null)
                return NotFound(new { message = "Cliente da academia nao encontrado para este usuario." });

            if (string.IsNullOrWhiteSpace(clienteAcademia.UserId))
            {
                clienteAcademia.UserId = currentSession.UserId;
                await _unitOfWork.ClientesAcademiaRepository.Atualizar(clienteAcademia);
                await _unitOfWork.CommitAsync();
            }

            return Ok(MapClienteAcademia(clienteAcademia));
        }

        [HttpPost("Cadastrar")]
        public async Task<IActionResult> Cadastrar(
            [FromBody] ClientesAcademiaViewModel model)
        {
            try
            {
                if (model == null)
                    return BadRequest(new { message = "Dados do cliente da academia sao obrigatorios." });

                var operationalContext =
                    await _operationalContextService.RequireScopeAsync(
                        "unit.clients.write",
                        model.EmpresaId,
                        model.EstabelecimentoId);

                model.EmpresaId = operationalContext.ActiveEmpresaId;
                model.EstabelecimentoId = operationalContext.ActiveEstabelecimentoId;

                var validationMessage = await ValidarClienteAcademiaAsync(model);
                if (validationMessage != null)
                    return BadRequest(new { message = validationMessage });

                var promocaoUsuarioMessage = await GarantirRoleClienteAcademiaAsync(
                    model.UserId,
                    model.EmpresaId,
                    model.EstabelecimentoId);
                if (promocaoUsuarioMessage != null)
                    return BadRequest(new { message = promocaoUsuarioMessage });

                var clienteSistemaId =
                    await ObterOuCriarClienteSistemaPorEmpresaAsync(model.EmpresaId);

                var clienteAcademia = new ClientesAcademia
                {
                    DataCadastro =
                        model.DataCadastro == default ? DateTime.Now : model.DataCadastro
                };

                clienteAcademia.AtualizarDados(
                    model.NomeCliente,
                    model.Contato,
                    model.Email,
                    model.UserId,
                    model.EmpresaId,
                    model.EstabelecimentoId,
                    clienteSistemaId,
                    model.Endereco,
                    model.Numero,
                    model.Bairro,
                    model.Cidade,
                    model.Estado,
                    model.Cep);

                await _unitOfWork.ClientesAcademiaRepository.Cadastrar(
                    clienteAcademia);

                return Ok(new
                {
                    message = "Cliente da academia cadastrado com sucesso.",
                    data = new { clienteAcademia.Id }
                });
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao cadastrar cliente da academia.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        [HttpPut("Atualizar/{id:long}")]
        public async Task<IActionResult> Atualizar(
            long id,
            [FromBody] ClientesAcademiaViewModel model)
        {
            try
            {
                if (model == null)
                    return BadRequest(new { message = "Dados do cliente da academia sao obrigatorios." });

                var operationalContext =
                    await _operationalContextService.RequireScopeAsync(
                        "unit.clients.write",
                        model.EmpresaId,
                        model.EstabelecimentoId);

                if (id <= 0)
                    return BadRequest(new { message = "Id do cliente da academia invalido." });

                var clienteAcademia =
                    await _unitOfWork.ClientesAcademiaRepository.BuscarPorIdAsync(id);
                if (clienteAcademia == null)
                    return NotFound(new { message = "Cliente da academia nao encontrado." });

                EnsureClienteNoContextoAtivo(clienteAcademia, operationalContext);

                model.EmpresaId = operationalContext.ActiveEmpresaId;
                model.EstabelecimentoId = operationalContext.ActiveEstabelecimentoId;

                var validationMessage = await ValidarClienteAcademiaAsync(model, id);
                if (validationMessage != null)
                    return BadRequest(new { message = validationMessage });

                var promocaoUsuarioMessage = await GarantirRoleClienteAcademiaAsync(
                    model.UserId,
                    model.EmpresaId,
                    model.EstabelecimentoId);
                if (promocaoUsuarioMessage != null)
                    return BadRequest(new { message = promocaoUsuarioMessage });

                var clienteSistemaId =
                    await ObterOuCriarClienteSistemaPorEmpresaAsync(model.EmpresaId);

                clienteAcademia.AtualizarDados(
                    model.NomeCliente,
                    model.Contato,
                    model.Email,
                    model.UserId,
                    model.EmpresaId,
                    model.EstabelecimentoId,
                    clienteSistemaId,
                    model.Endereco,
                    model.Numero,
                    model.Bairro,
                    model.Cidade,
                    model.Estado,
                    model.Cep);

                await _unitOfWork.ClientesAcademiaRepository.Atualizar(
                    clienteAcademia);
                await _unitOfWork.CommitAsync();

                return Ok(new
                {
                    message = "Cliente da academia atualizado com sucesso."
                });
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao atualizar cliente da academia.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        [HttpDelete("Excluir/{id:long}")]
        public async Task<IActionResult> Excluir(long id)
        {
            try
            {
                var operationalContext =
                    await _operationalContextService.RequireScopeAsync("unit.clients.write");

                if (id <= 0)
                    return BadRequest(new { message = "Id do cliente da academia invalido." });

                var clienteAcademia =
                    await _unitOfWork.ClientesAcademiaRepository.BuscarPorIdAsync(id);
                if (clienteAcademia == null)
                    return NotFound(new { message = "Cliente da academia nao encontrado." });

                EnsureClienteNoContextoAtivo(clienteAcademia, operationalContext);

                if (await _unitOfWork.ClientesAcademiaRepository.PossuiAgendamentosAsync(id))
                {
                    return Conflict(new
                    {
                        message =
                            "O cliente da academia possui agendamentos vinculados e nao pode ser excluido."
                    });
                }

                await _unitOfWork.ClientesAcademiaRepository.Excluir(id);
                return Ok(new
                {
                    message = "Cliente da academia excluido com sucesso."
                });
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao excluir cliente da academia.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        private static ClienteAcademiaResponseViewModel MapClienteAcademia(
            ClientesAcademia clienteAcademia)
        {
            return new ClienteAcademiaResponseViewModel
            {
                Id = clienteAcademia.Id,
                NomeCliente = clienteAcademia.NomeCliente,
                DataCadastro = clienteAcademia.DataCadastro,
                Contato = clienteAcademia.Contato,
                Email = clienteAcademia.Email,
                Endereco = clienteAcademia.Endereco,
                Numero = clienteAcademia.Numero,
                Bairro = clienteAcademia.Bairro,
                Cidade = clienteAcademia.Cidade,
                Estado = clienteAcademia.Estado,
                Cep = clienteAcademia.CEP,
                UserId = clienteAcademia.UserId,
                EmpresaId = clienteAcademia.EmpresaId,
                EstabelecimentoId = clienteAcademia.EstabelecimentoId,
                EstabelecimentoNomeFantasia = clienteAcademia.Estabelecimento?.NomeFantasia,
                ClientesSistemaId = clienteAcademia.ClientesSistemaId,
                ClienteSistemaNomeFantasia =
                    clienteAcademia.ClientesSistema?.NomeFantasia,
            };
        }

        private async Task<string?> ValidarClienteAcademiaAsync(
            ClientesAcademiaViewModel model,
            long? ignoreId = null)
        {
            if (model == null)
                return "Dados do cliente da academia sao obrigatorios.";

            if (string.IsNullOrWhiteSpace(model.NomeCliente)
                || string.IsNullOrWhiteSpace(model.Contato)
                || string.IsNullOrWhiteSpace(model.Endereco)
                || string.IsNullOrWhiteSpace(model.Bairro)
                || string.IsNullOrWhiteSpace(model.Cidade)
                || string.IsNullOrWhiteSpace(model.Estado)
                || model.Numero <= 0
                || model.EmpresaId <= 0
                || model.EstabelecimentoId <= 0)
            {
                return "Preencha todos os dados obrigatorios do cliente da academia.";
            }

            if (!string.IsNullOrWhiteSpace(model.UserId))
            {
                var usuario = await _unitOfWork.UsuariosRepository.FindUserById(model.UserId);

                if (usuario == null)
                    return "Usuario informado nao foi encontrado.";

                var usuarioJaVinculado =
                    await _unitOfWork.ClientesAcademiaRepository.ExisteVinculoUsuarioAsync(
                        model.UserId,
                        ignoreId);

                if (usuarioJaVinculado)
                    return "Este usuario ja esta vinculado a outro cliente da academia.";
            }

            var empresa =
                await _unitOfWork.EmpresasRepository.BuscarPorId(model.EmpresaId);
            if (empresa == null)
                return "Empresa informada nao foi encontrada.";

            var estabelecimento =
                await _unitOfWork.EstabelecimentosRepository.BuscarPorId(model.EstabelecimentoId);
            if (estabelecimento == null || estabelecimento.EmpresaId != model.EmpresaId)
            {
                return "Estabelecimento informado nao pertence a empresa selecionada.";
            }

            var existeDuplicidade =
                await _unitOfWork.ClientesAcademiaRepository.ExisteClienteAcademiaAsync(
                    model.Email?.Trim(),
                    model.Contato?.Trim(),
                    model.EmpresaId,
                    model.EstabelecimentoId,
                    ignoreId);

            if (existeDuplicidade)
            {
                return "Ja existe um cliente da academia com este contato ou e-mail para esta unidade.";
            }

            return null;
        }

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

        private static void EnsureClienteNoContextoAtivo(
            ClientesAcademia clienteAcademia,
            OperationalContextSnapshotDto operationalContext)
        {
            if (clienteAcademia.EmpresaId != operationalContext.ActiveEmpresaId ||
                clienteAcademia.EstabelecimentoId != operationalContext.ActiveEstabelecimentoId)
            {
                throw new AuthException(
                    fourfit.Core.Auth.Contracts.AuthErrorCodes.NoContext,
                    "O cliente informado nao pertence a unidade ativa da sessao.");
            }
        }

        private bool IsSelfServiceAlunoRequest(string? userId, string? email)
        {
            var currentSession = _currentSessionContextAccessor.GetCurrent();
            if (!currentSession.IsAuthenticated || string.IsNullOrWhiteSpace(currentSession.UserId))
                return false;

            var isAluno =
                currentSession.HasRole("ALUNO") ||
                currentSession.HasRole("CLIENTE_ACADEMIA") ||
                string.Equals(currentSession.ActiveProfile, "ALUNO", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(currentSession.ActiveProfile, "CLIENTE_ACADEMIA", StringComparison.OrdinalIgnoreCase);

            return isAluno && IsCurrentUser(userId, email);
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

        private async Task<string?> GarantirRoleClienteAcademiaAsync(
            string? userId,
            int empresaId,
            int estabelecimentoId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return null;

            var usuario = await _unitOfWork.UsuariosRepository.FindUserById(userId);
            if (usuario == null)
                return "Usuario informado nao foi encontrado.";

            if (usuario.EmpresaId.HasValue &&
                usuario.EmpresaId.Value > 0 &&
                usuario.EmpresaId.Value != empresaId)
            {
                return "Este usuario ja esta vinculado a outra empresa.";
            }

            usuario.EmpresaId = empresaId;
            usuario.EstabelecimentoId = estabelecimentoId;

            var resultadoAtualizacao = await _unitOfWork.UsuariosRepository.UpdateUserAsync(usuario);
            if (!resultadoAtualizacao.Succeeded)
            {
                return resultadoAtualizacao.Errors.FirstOrDefault()?.Description
                    ?? "Nao foi possivel atualizar o contexto do usuario.";
            }

            var roles = await _unitOfWork.UsuariosRepository.GetRoles(usuario);
            if (roles.Any(role => string.Equals(role, "CLIENTE_ACADEMIA", StringComparison.OrdinalIgnoreCase)))
                return null;

            var resultadoRole = await _unitOfWork.UsuariosRepository.AddToRoleAsync(usuario, "CLIENTE_ACADEMIA");
            if (!resultadoRole.Succeeded)
            {
                return resultadoRole.Errors.FirstOrDefault()?.Description
                    ?? "Nao foi possivel vincular a role CLIENTE_ACADEMIA ao usuario.";
            }

            return null;
        }
    }
}
