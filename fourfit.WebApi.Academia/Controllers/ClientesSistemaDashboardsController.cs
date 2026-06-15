using fourfit.Core.Auth.Exceptions;
using fourfit.Core.Auth.Operational;
using fourfit.Domain.Intefaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace fourfit.WebApi.Academia.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    [Authorize]
    public class ClientesSistemaDashboardsController : ControllerBase
    {
        private readonly IClienteSistemasDashboardsRepository _clienteSistemasDashboardsRepository;
        private readonly IOperationalContextService _operationalContextService;

        public ClientesSistemaDashboardsController(
            IClienteSistemasDashboardsRepository clienteSistemasDashboardsRepository,
            IOperationalContextService operationalContextService)
        {
            _clienteSistemasDashboardsRepository = clienteSistemasDashboardsRepository;
            _operationalContextService = operationalContextService;
        }

        [HttpGet("ClientesSistemaDashboard")]
        public async Task<IActionResult> ClientesSistemaDashboard()
        {
            try
            {
                await _operationalContextService.RequireScopeAsync("unit.dashboard.read");

                var resultado = await _clienteSistemasDashboardsRepository.GetAll();
                if (!resultado.Any())
                    return NoContent();

                return Ok(resultado.ToList());
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
        }

        [HttpGet("Dashbords")]
        public async Task<IActionResult> Dashbords()
        {
            try
            {
                await _operationalContextService.RequireScopeAsync("unit.dashboard.read");

                var resultado = await _clienteSistemasDashboardsRepository.TotalDashoards();
                if (resultado == null)
                    return NoContent();

                return Ok(resultado);
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
        }
    }
}
