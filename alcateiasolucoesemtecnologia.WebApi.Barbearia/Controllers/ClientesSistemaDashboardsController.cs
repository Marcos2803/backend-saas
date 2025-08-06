using alcateiasolucoesemtecnologia.Domain.Intefaces;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace alcateiasolucoesemtecnologia.WebApi.Barbearia.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ClientesSistemaDashboardsController : ControllerBase
    {
        private readonly IClienteSistemasDashboardsRepository _clienteSistemasDashboardsRepository;

        public ClientesSistemaDashboardsController(IClienteSistemasDashboardsRepository clienteSistemasDashboardsRepository)
        {
            _clienteSistemasDashboardsRepository = clienteSistemasDashboardsRepository;
        }
        [HttpGet("ClientesSistemaDashboard")]
        public async Task<IActionResult> ClientesSistemaDashboard()
        {
            try
            {
                var resultado = await _clienteSistemasDashboardsRepository.GetAll();
                if(!resultado.Any()) 
                    return NoContent();

                return Ok(resultado.ToList());
            }
            catch (Exception)
            {

                throw;
            }
        }

        [HttpGet("Dashbords")]
        public async Task<IActionResult> Dashbords()
        {
            try
            {
                var resultado = await _clienteSistemasDashboardsRepository.TotalDashoards();
                if (resultado==null)
                    return NoContent();

                return Ok(resultado);
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
