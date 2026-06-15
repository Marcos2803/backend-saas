using AutoMapper;
using fourfit.Domain.Entities;
using fourfit.Domain.Intefaces;
using fourfit.WebApi.Academia.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace fourfit.WebApi.Academia.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class TipoUsuarioController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<TipoUsuarioController> _logger;
        private readonly IMapper _mapper;
        private readonly ILogsErrorRepository _logsErrorRepository;

        public TipoUsuarioController(IUnitOfWork unitOfWork, ILogger<TipoUsuarioController> logger, 
            IMapper mapper,
            ILogsErrorRepository logsErrorRepository)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
            _logsErrorRepository = logsErrorRepository;
        }
        [Authorize]
        [HttpPost("Cadastrar")]
        public IActionResult Cadastrar(TipoUsuarioViewModel model)
        {
            return BadRequest(new
            {
                message = "Fluxo legado de tipo de conta desativado. O cadastro publico cria apenas administradores da empresa, e os usuarios secundarios devem ser cadastrados no painel interno."
            });
        }
    }
}
