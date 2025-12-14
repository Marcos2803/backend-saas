using alcateiasolucoesemtecnologia.Domain.Entities;
using alcateiasolucoesemtecnologia.Domain.Intefaces;
using alcateiasolucoesemtecnologia.WebApi.Barbearia.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace alcateiasolucoesemtecnologia.WebApi.Barbearia.Controllers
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
        [HttpPost("Cadastrar")]
        [Authorize]
        public async Task<IActionResult> Cadastrar(TipoUsuarioViewModel model)
        {
            try
            {
                var mapp = _mapper.Map<TipoUsuario>(model);
                await _unitOfWork.TipoUsuarioRepository.Cadastrar(mapp);
                return Ok(new { message = "Cadastro realizado com sucesso" });
            }
            catch (Exception ex)
            {

                _logger.LogError(ex, "Erro ao adicionar o tipo de usuário.");
                await _logsErrorRepository.Register(new LogsError
                {
                    DataLog = DateTime.Now,
                    Message = $"Erro ao adicionar o tipo de usuário. Detalhes {ex.Message}"
                });
                throw new Exception(ex.Message);
            }
        }
    }
}
