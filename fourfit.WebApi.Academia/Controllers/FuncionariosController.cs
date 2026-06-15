using AutoMapper;
using fourfit.Core.Auth.Contracts;
using fourfit.Core.Auth.Exceptions;
using fourfit.Core.Auth.Operational;
using fourfit.Domain.Entities;
using fourfit.Domain.Intefaces;
using fourfit.WebApi.Academia.ViewModels.Funcionarios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace fourfit.WebApi.Academia.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    [Authorize]
    public class FuncionariosController : ControllerBase
    {
        private readonly ILogger<FuncionariosController> _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogsErrorRepository _logsErrorRepository;
        private readonly IMapper _mapper;
        private readonly IOperationalContextService _operationalContextService;

        public FuncionariosController(
            ILogger<FuncionariosController> logger,
            IUnitOfWork unitOfWork,
            ILogsErrorRepository logsErrorRepository,
            IMapper mapper,
            IOperationalContextService operationalContextService)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _logsErrorRepository = logsErrorRepository;
            _mapper = mapper;
            _operationalContextService = operationalContextService;
        }

        [HttpPost("Cadastrar")]
        public async Task<IActionResult> Cadastrar([FromBody] CadastroFuncionarioViewModel model)
        {
            try
            {
                if (model == null)
                    return BadRequest(new { message = "Dados do funcionário são obrigatórios." });

                var operationalContext = await _operationalContextService.RequireScopeAsync(
                    "unit.staff.write",
                    model.EmpresaId,
                    model.EstabelecimentoId);

                model.EmpresaId = operationalContext.ActiveEmpresaId;
                model.EstabelecimentoId = operationalContext.ActiveEstabelecimentoId;

                var validationMessage = await ValidarFuncionarioAsync(model);
                if (validationMessage != null)
                    return BadRequest(new { message = validationMessage });

                var promocaoUsuarioMessage = await GarantirRoleFuncionarioAsync(
                    model.UserId,
                    operationalContext.ActiveEmpresaId,
                    operationalContext.ActiveEstabelecimentoId);
                if (promocaoUsuarioMessage != null)
                    return BadRequest(new { message = promocaoUsuarioMessage });

                var funcionario = new Funcionarios
                {
                    DataCriacao = DateTime.Now,
                };

                funcionario.AtualizarDados(
                    model.NomeFuncionario,
                    model.Rg,
                    model.Cpf_Cnpj,
                    model.DataNascimento,
                    model.Celular,
                    model.Email,
                    model.Endereco,
                    model.UserId,
                    model.CargoId,
                    operationalContext.ActiveEmpresaId,
                    operationalContext.ActiveEstabelecimentoId,
                    model.Ativo ?? true);

                await _unitOfWork.FuncionariosRepository.Cadastrar(funcionario);

                return Ok(new
                {
                    message = "Funcionário cadastrado com sucesso.",
                    data = new { funcionario.Id }
                });
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao cadastrar funcionário.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        [HttpPut("Atualizar/{id:int}")]
        public async Task<IActionResult> Atualizar(int id, [FromBody] CadastroFuncionarioViewModel model)
        {
            try
            {
                if (model == null)
                    return BadRequest(new { message = "Dados do funcionário são obrigatórios." });

                var operationalContext = await _operationalContextService.RequireScopeAsync(
                    "unit.staff.write",
                    model.EmpresaId,
                    model.EstabelecimentoId);

                if (id <= 0)
                    return BadRequest(new { message = "Id do funcionário inválido." });

                var funcionario = await _unitOfWork.FuncionariosRepository.BuscarPorIdAsync(id);
                if (funcionario == null)
                    return NotFound(new { message = "Funcionário não encontrado." });

                EnsureFuncionarioNoContextoAtivo(funcionario, operationalContext);

                model.EmpresaId = operationalContext.ActiveEmpresaId;
                model.EstabelecimentoId = operationalContext.ActiveEstabelecimentoId;

                var validationMessage = await ValidarFuncionarioAsync(model, id);
                if (validationMessage != null)
                    return BadRequest(new { message = validationMessage });

                var promocaoUsuarioMessage = await GarantirRoleFuncionarioAsync(
                    model.UserId,
                    operationalContext.ActiveEmpresaId,
                    operationalContext.ActiveEstabelecimentoId);
                if (promocaoUsuarioMessage != null)
                    return BadRequest(new { message = promocaoUsuarioMessage });

                funcionario.AtualizarDados(
                    model.NomeFuncionario,
                    model.Rg,
                    model.Cpf_Cnpj,
                    model.DataNascimento,
                    model.Celular,
                    model.Email,
                    model.Endereco,
                    model.UserId,
                    model.CargoId,
                    operationalContext.ActiveEmpresaId,
                    operationalContext.ActiveEstabelecimentoId,
                    model.Ativo ?? funcionario.Ativo);

                await _unitOfWork.FuncionariosRepository.Atualizar(funcionario);
                await _unitOfWork.CommitAsync();

                return Ok(new { message = "Funcionário atualizado com sucesso." });
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao atualizar funcionário.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        [HttpDelete("Excluir/{id:int}")]
        public async Task<IActionResult> Excluir(int id)
        {
            try
            {
                var operationalContext = await _operationalContextService.RequireScopeAsync("unit.staff.write");

                if (id <= 0)
                    return BadRequest(new { message = "Id do funcionário inválido." });

                var funcionario = await _unitOfWork.FuncionariosRepository.BuscarPorIdAsync(id);
                if (funcionario == null)
                    return NotFound(new { message = "Funcionário não encontrado." });

                EnsureFuncionarioNoContextoAtivo(funcionario, operationalContext);

                funcionario.Desativar();
                await _unitOfWork.FuncionariosRepository.Atualizar(funcionario);
                await _unitOfWork.CommitAsync();

                return Ok(new { message = "Funcionário desativado com sucesso." });
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao excluir funcionário.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        [HttpGet("ObterFuncionarios")]
        public async Task<IActionResult> ObterFuncionarios(int empresaId, int estabelecimentoId)
        {
            try
            {
                var operationalContext = await _operationalContextService.RequireScopeAsync(
                    "unit.staff.read",
                    empresaId,
                    estabelecimentoId);

                var incluirRegistrosLegadosDaEmpresa =
                    string.Equals(
                        operationalContext.ActiveProfile,
                        "ADMINISTRADOR_EMPRESA",
                        StringComparison.OrdinalIgnoreCase);

                var funcionarios = await _unitOfWork.FuncionariosRepository.BuscarFuncionariosPorEmpresaEstabelecimento(
                    operationalContext.ActiveEmpresaId,
                    operationalContext.ActiveEstabelecimentoId,
                    incluirRegistrosLegadosDaEmpresa);

                return Ok(MapFuncionarios(funcionarios));
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao listar funcionários.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        [HttpGet("BuscarPorNome")]
        public async Task<IActionResult> BuscarPorNome([FromQuery] string nome, [FromQuery] int empresaId, [FromQuery] int estabelecimentoId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(nome))
                    return BadRequest(new { message = "Informe o nome do funcionário." });

                var operationalContext = await _operationalContextService.RequireScopeAsync(
                    "unit.staff.read",
                    empresaId,
                    estabelecimentoId);

                var incluirRegistrosLegadosDaEmpresa =
                    string.Equals(
                        operationalContext.ActiveProfile,
                        "ADMINISTRADOR_EMPRESA",
                        StringComparison.OrdinalIgnoreCase);

                var funcionarios = await _unitOfWork.FuncionariosRepository.BuscarPorNome(
                    nome,
                    operationalContext.ActiveEmpresaId,
                    operationalContext.ActiveEstabelecimentoId,
                    incluirRegistrosLegadosDaEmpresa);

                return Ok(MapFuncionarios(funcionarios));
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao buscar funcionários por nome.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        [HttpPost("CadastrarServicoParaFuncionario")]
        public async Task<IActionResult> CadastrarServicoParaFuncionario(FuncionarioServicosViewModel model)
        {
            try
            {
                var operationalContext = await _operationalContextService.RequireScopeAsync("unit.staff.write");

                var funcionario = await _unitOfWork.FuncionariosRepository.BuscarPorIdAsync(model.FuncionarioId);
                if (funcionario == null)
                    return NotFound(new { message = "Funcionário não encontrado." });

                EnsureFuncionarioNoContextoAtivo(funcionario, operationalContext);

                var map = _mapper.Map<FuncionarioServicos>(model);
                await _unitOfWork.FuncionariosRepository.CadastrarServicoFuncionario(map);
                return Ok(new { message = "Registro feito com sucesso." });
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao vincular serviço ao funcionário.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        [HttpGet("BuscarServicoParaFuncionario")]
        public async Task<IActionResult> BuscarServicoParaFuncionario(int funcionarioId)
        {
            try
            {
                var operationalContext = await _operationalContextService.RequireScopeAsync("unit.staff.read");

                var funcionario = await _unitOfWork.FuncionariosRepository.BuscarPorIdAsync(funcionarioId);
                if (funcionario == null)
                    return NotFound(new { message = "Funcionário não encontrado." });

                EnsureFuncionarioNoContextoAtivo(funcionario, operationalContext);

                var resultado = await _unitOfWork.FuncionariosRepository.BuscarServicosPorFuncionario(funcionarioId);
                return Ok(resultado.Select(x => new
                {
                    x.Id,
                    x.Preco,
                    x.Duracao,
                    x.Servicos!.NomeServico
                }).ToList());
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao obter serviços do funcionário.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        private IEnumerable<FuncionarioResponseViewModel> MapFuncionarios(IEnumerable<Funcionarios?> funcionarios)
        {
            return funcionarios.Where(x => x != null).Select(x => new
            {
                x!.Id,
                x.NomeFuncionario,
                x.Rg,
                x.Cpf_Cnpj,
                x.DataNascimento,
                x.Celular,
                x.Email,
                ativo = x.Ativo ?? true,
                endereco = x.Endereco,
                x.UserId,
                x.CargoId,
                cargo = x.Cargos?.Cargo,
                cargoDescricao = x.Cargos?.Descricao ?? x.Cargos?.Cargo,
                x.EmpresaId,
                x.EstabelecimentoId,
                empresaRazaoSocial = x.Empresas?.RazaoSocial,
                estabelecimentoNomeFantasia = x.Estabelecimentos?.NomeFantasia,
                avatar = x.Usuarios?.Profiles?.FirstOrDefault()?.ClientesBlobs?.Blobs,
            })
            .Select(x => new FuncionarioResponseViewModel
            {
                Id = x.Id,
                NomeFuncionario = x.NomeFuncionario,
                Rg = x.Rg,
                Cpf_Cnpj = x.Cpf_Cnpj,
                DataNascimento = x.DataNascimento,
                Celular = x.Celular,
                Email = x.Email,
                Ativo = x.ativo,
                Endereco = x.endereco,
                UserId = x.UserId,
                CargoId = x.CargoId,
                Cargo = x.cargo,
                CargoDescricao = x.cargoDescricao,
                EmpresaId = x.EmpresaId,
                EstabelecimentoId = x.EstabelecimentoId,
                EmpresaRazaoSocial = x.empresaRazaoSocial,
                EstabelecimentoNomeFantasia = x.estabelecimentoNomeFantasia,
                Avatar = x.avatar,
            });
        }

        private async Task<string?> ValidarFuncionarioAsync(CadastroFuncionarioViewModel model, int? funcionarioId = null)
        {
            if (model == null)
                return "Dados do funcionário são obrigatórios.";

            if (string.IsNullOrWhiteSpace(model.NomeFuncionario)
                || string.IsNullOrWhiteSpace(model.Rg)
                || string.IsNullOrWhiteSpace(model.Cpf_Cnpj)
                || string.IsNullOrWhiteSpace(model.Celular)
                || string.IsNullOrWhiteSpace(model.Endereco))
            {
                return "Preencha todos os campos obrigatórios do funcionário.";
            }

            if (model.CargoId <= 0 || model.EmpresaId <= 0 || model.EstabelecimentoId <= 0)
                return "Cargo, empresa e estabelecimento são obrigatórios.";

            var cargo = await _unitOfWork.CargosRepository.BuscarPorIdAsync(model.CargoId);
            if (cargo == null)
                return "Cargo informado não foi encontrado.";

            var estabelecimento = await _unitOfWork.EstabelecimentosRepository.BuscarEstabelecimentoPorIdEmpresa(model.EstabelecimentoId);
            if (estabelecimento == null || estabelecimento.EmpresaId != model.EmpresaId)
                return "Estabelecimento não faz parte desta empresa.";

            var existeDuplicidade = await _unitOfWork.FuncionariosRepository.ExisteCpfOuEmailAsync(
                model.Cpf_Cnpj.Trim(),
                model.Email?.Trim() ?? string.Empty,
                model.EmpresaId,
                funcionarioId);

            if (existeDuplicidade)
                return "Já existe um funcionário com este CPF/CNPJ ou e-mail nesta empresa.";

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

        private static void EnsureFuncionarioNoContextoAtivo(
            Funcionarios funcionario,
            OperationalContextSnapshotDto operationalContext)
        {
            if (funcionario.EmpresaId != operationalContext.ActiveEmpresaId ||
                funcionario.EstabelecimentoId != operationalContext.ActiveEstabelecimentoId)
            {
                throw new AuthException(
                    AuthErrorCodes.NoContext,
                    "O funcionário informado nao pertence a unidade ativa da sessao.");
            }
        }

        private async Task<string?> GarantirRoleFuncionarioAsync(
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
            if (roles.Any(role => string.Equals(role, "FUNCIONARIO", StringComparison.OrdinalIgnoreCase)))
                return null;

            var resultadoRole = await _unitOfWork.UsuariosRepository.AddToRoleAsync(usuario, "FUNCIONARIO");
            if (!resultadoRole.Succeeded)
            {
                return resultadoRole.Errors.FirstOrDefault()?.Description
                    ?? "Nao foi possivel vincular a role FUNCIONARIO ao usuario.";
            }

            return null;
        }
    }
}
