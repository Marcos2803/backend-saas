using alcateiasolucoesemtecnologia.Domain.Entities;
using alcateiasolucoesemtecnologia.Domain.Intefaces;
using alcateiasolucoesemtecnologia.Domain.Services;
using alcateiasolucoesemtecnologia.WebApi.Barbearia.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace alcateiasolucoesemtecnologia.WebApi.Barbearia.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AgendamentosController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AgendamentosController(IUnitOfWork unitOfWork, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }
        [HttpPost("CadastrarClientes")]
        public async Task<IActionResult> CadastrarClientes(ClientesSistemaViewModel model)
        {
            try
            {
                var map = _mapper.Map<ClientesSistema>(model);
                await _unitOfWork.clientesSistemaRepository.Cadastrar(map);
                return Ok("Cliente cadastrado com sucesso!");
            }
            catch (Exception ex)
            {

                var httpContext = _httpContextAccessor.HttpContext;
                await ErrorLoggerService.LogErrorAsync(
                    _unitOfWork,
                    "CadastrarClientes",
                    ex.Message,
                    null,
                    httpContext
                    );

                throw ex;
            }
        }

        [HttpPost("MarcarAgendamento")]
        public async Task<IActionResult> MarcarAgendamento(ClientesBarbeariaViewModel model)
        {
            try
            {
                var map = _mapper.Map<ClientesBarbearia>(model);
                await _unitOfWork.ClientesBarbeariaRepository.Cadastrar(map);
                return Ok($"Hora agendanda com sucesso para {model.NomeCliente}");
            }
            catch (Exception ex)
            {

                var httpContext = _httpContextAccessor.HttpContext;
                await ErrorLoggerService.LogErrorAsync(
                    _unitOfWork,
                    "MarcarAgendamento",
                    ex.Message,
                    null,
                    httpContext
                    );

                throw ex;
            }
        }
    }
}
