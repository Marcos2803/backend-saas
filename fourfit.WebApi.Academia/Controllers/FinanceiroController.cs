using fourfit.Core.Auth.Exceptions;
using fourfit.Core.Auth.Operational;
using fourfit.Core.Financeiro;
using fourfit.Core.Financeiro.Contracts;
using fourfit.Domain.Entities.Financeiro;
using fourfit.Domain.Enumerables;
using fourfit.Domain.Intefaces;
using fourfit.WebApi.Academia.ViewModels.Financeiro;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace fourfit.WebApi.Academia.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    [Authorize]
    public class FinanceiroController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFinanceiroContaReceberService _financeiroContaReceberService;
        private readonly IFinanceiroRecebimentoService _financeiroRecebimentoService;
        private readonly IFinanceiroAdministrativoReadService _financeiroAdministrativoReadService;
        private readonly IOperationalContextService _operationalContextService;

        public FinanceiroController(
            IUnitOfWork unitOfWork,
            IFinanceiroContaReceberService financeiroContaReceberService,
            IFinanceiroRecebimentoService financeiroRecebimentoService,
            IFinanceiroAdministrativoReadService financeiroAdministrativoReadService,
            IOperationalContextService operationalContextService)
        {
            _unitOfWork = unitOfWork;
            _financeiroContaReceberService = financeiroContaReceberService;
            _financeiroRecebimentoService = financeiroRecebimentoService;
            _financeiroAdministrativoReadService = financeiroAdministrativoReadService;
            _operationalContextService = operationalContextService;
        }

        [HttpGet("Dashboard")]
        public async Task<IActionResult> Dashboard([FromQuery] long estabelecimentoId, [FromQuery] DateTime? referencia = null)
        {
            try
            {
                var operationalContext = await RequireFinanceScopeAsync("unit.finance.read", estabelecimentoId);

                var result = await _financeiroAdministrativoReadService.ObterDashboardAsync(
                    operationalContext.ActiveEstabelecimentoId,
                    referencia ?? DateTime.Today);

                return Ok(result);
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("ContasReceber")]
        public async Task<IActionResult> ObterContasReceber(
            [FromQuery] long estabelecimentoId,
            [FromQuery] DateTime inicio,
            [FromQuery] DateTime fim)
        {
            try
            {
                var operationalContext = await RequireFinanceScopeAsync("unit.finance.read", estabelecimentoId);

                var contas = await _financeiroAdministrativoReadService.ObterContasReceberAsync(
                    operationalContext.ActiveEstabelecimentoId,
                    inicio,
                    fim);

                return Ok(contas);
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("Inadimplencia")]
        public async Task<IActionResult> ObterInadimplencia([FromQuery] long estabelecimentoId, [FromQuery] DateTime? referencia = null)
        {
            try
            {
                var operationalContext = await RequireFinanceScopeAsync("unit.finance.read", estabelecimentoId);

                var result = await _financeiroAdministrativoReadService.ObterInadimplenciaAsync(
                    operationalContext.ActiveEstabelecimentoId,
                    referencia ?? DateTime.Today);

                return Ok(result);
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("MovimentosCaixa")]
        public async Task<IActionResult> ObterMovimentosCaixa(
            [FromQuery] long estabelecimentoId,
            [FromQuery] DateTime inicio,
            [FromQuery] DateTime fim)
        {
            try
            {
                var operationalContext = await RequireFinanceScopeAsync("unit.finance.read", estabelecimentoId);

                var movimentos = await _financeiroAdministrativoReadService.ObterMovimentosCaixaAsync(
                    operationalContext.ActiveEstabelecimentoId,
                    inicio,
                    fim);

                return Ok(movimentos);
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("ContasReceber/{id:long}/Conciliacao")]
        public async Task<IActionResult> ObterConciliacaoContaReceber(long id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new { message = "Conta a receber invalida." });
                }

                var conta = await _unitOfWork.ContaReceberRepository.BuscarPorIdAsync(id);
                if (conta == null)
                {
                    return NotFound(new { message = "Conta a receber nao encontrada." });
                }

                await _operationalContextService.RequireScopeAsync(
                    "unit.finance.read",
                    empresaId: checked((int)conta.EmpresaId),
                    estabelecimentoId: checked((int)conta.EstabelecimentoId));

                var detalhe = await _financeiroAdministrativoReadService.ObterConciliacaoContaReceberAsync(id);
                if (detalhe == null)
                {
                    return NotFound(new { message = "Conciliacao nao encontrada para a conta informada." });
                }

                return Ok(detalhe);
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("ContasReceber/{id:long}/Baixar")]
        public async Task<IActionResult> BaixarConta(long id, [FromBody] RecebimentoViewModel model)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new { message = "Conta a receber invalida." });
                }

                if (!Enum.TryParse<MetodoPagamentoEnum>(model.MetodoPagamento, true, out var metodoPagamento))
                {
                    return BadRequest(new { message = "Metodo de pagamento invalido." });
                }

                var conta = await _unitOfWork.ContaReceberRepository.BuscarPorIdAsync(id);
                if (conta == null)
                {
                    return NotFound(new { message = "Conta a receber nao encontrada." });
                }

                await _operationalContextService.RequireScopeAsync(
                    "unit.finance.write",
                    empresaId: checked((int)conta.EmpresaId),
                    estabelecimentoId: checked((int)conta.EstabelecimentoId));

                Recebimento recebimento;
                try
                {
                    recebimento = await _financeiroRecebimentoService.RegistrarAsync(new RegistrarRecebimentoCommand
                    {
                        ContaReceberId = id,
                        MetodoPagamento = metodoPagamento,
                        ValorRecebido = model.ValorRecebido,
                        ValorDescontoAplicado = model.ValorDescontoAplicado,
                        ValorJurosAplicado = model.ValorJurosAplicado,
                        ValorMultaAplicada = model.ValorMultaAplicada,
                        DataRecebimento = model.DataRecebimento,
                        ComprovanteReferencia = model.ComprovanteReferencia,
                        Observacao = model.Observacao
                    });
                }
                catch (InvalidOperationException ex)
                {
                    return Conflict(new { message = ex.Message });
                }

                return Ok(new
                {
                    message = "Recebimento registrado com sucesso.",
                    data = new
                    {
                        recebimento.Id,
                        recebimento.ContaReceberId,
                        recebimento.ValorLiquidoRecebido,
                        recebimento.DataRecebimento
                    }
                });
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        private async Task<OperationalContextSnapshotDto> RequireFinanceScopeAsync(string requiredScope, long estabelecimentoId)
        {
            if (estabelecimentoId <= 0 || estabelecimentoId > int.MaxValue)
            {
                throw new InvalidOperationException("Estabelecimento invalido.");
            }

            return await _operationalContextService.RequireScopeAsync(
                requiredScope,
                estabelecimentoId: checked((int)estabelecimentoId));
        }
    }
}
