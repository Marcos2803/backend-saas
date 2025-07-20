using Microsoft.AspNetCore.Mvc;

namespace alcateiasolucoesemtecnologia.WebApi.Barbearia.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GerenciamentoBarbearia : ControllerBase
    {
        [HttpGet]
        [Route("Gerenciamento")]
        public async Task<IActionResult> Gerenciamento()
        {
            return Ok();
        }
        [HttpPost]
        [Route("Cadastrar")]
        public async Task<IActionResult> Cadastrar()
        {
            return BadRequest();
        }
        [HttpPost]
        [Route("Excluir")]
        public async Task<IActionResult> Excluir()
        {
            return BadRequest();
        }
        [HttpPut]
        [Route("Atualizar")]
        public async Task<IActionResult> Atualizar()
        {
            return BadRequest();
        }

    }
}
