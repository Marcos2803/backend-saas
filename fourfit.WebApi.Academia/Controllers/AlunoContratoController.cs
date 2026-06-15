using fourfit.Core.Auth.Exceptions;
using fourfit.Core.Contratos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace fourfit.WebApi.Academia.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    [Authorize]
    public class AlunoContratoController : ControllerBase
    {
        private readonly IAlunoContratoConsultaApplicationService _alunoContratoConsultaApplicationService;

        public AlunoContratoController(IAlunoContratoConsultaApplicationService alunoContratoConsultaApplicationService)
        {
            _alunoContratoConsultaApplicationService = alunoContratoConsultaApplicationService;
        }

        [HttpGet("MeuContrato")]
        public async Task<IActionResult> ObterMeuContrato(CancellationToken cancellationToken)
        {
            try
            {
                var contrato = await _alunoContratoConsultaApplicationService.ObterMeuContratoAsync(cancellationToken);
                if (contrato == null)
                {
                    return NotFound(new
                    {
                        code = "CONTRATO_OPERACIONAL_INEXISTENTE",
                        message = "Contrato oficial do aluno nao encontrado para o contexto ativo."
                    });
                }

                return Ok(contrato);
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("MinhasMensalidades")]
        public async Task<IActionResult> ObterMinhasMensalidades(CancellationToken cancellationToken)
        {
            try
            {
                var mensalidades = await _alunoContratoConsultaApplicationService.ObterMinhasMensalidadesAsync(cancellationToken);
                return Ok(mensalidades);
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("MinhaElegibilidade")]
        public async Task<IActionResult> ObterMinhaElegibilidade(CancellationToken cancellationToken)
        {
            try
            {
                var elegibilidade = await _alunoContratoConsultaApplicationService.ObterMinhaElegibilidadeAsync(cancellationToken);
                return Ok(elegibilidade);
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
