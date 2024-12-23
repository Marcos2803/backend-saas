using alcateiasolucoesemtecnologia.Domain.Entities;
using alcateiasolucoesemtecnologia.Domain.Enumerables;
using alcateiasolucoesemtecnologia.Domain.Intefaces;
using alcateiasolucoesemtecnologia.Domain.Services;
using alcateiasolucoesemtecnologia.WebApi.Barbearia.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;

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
                await _unitOfWork.ClientesSistemaRepository.Cadastrar(map);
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

        [HttpPost("CadastrarClientesBarbearia")]
        public async Task<IActionResult> CadastrarClientesBarbearia(ClientesBarbeariaViewModel model)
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

        [HttpPost("CadastrarAgendamentos")]
        public async Task<IActionResult> CadastrarAgendamentos(AgendamentosViewModel model)
        {
            try
            {
                var haServicoAgendados = await _unitOfWork.AgendamentosRepository.GetStatus((int)model.ClienteBarbeariaId, (int)EnumStatus.Agendado);
                var clienteSistema = await _unitOfWork.ClientesSistemaRepository.BuscarPorId(model.ClienteSistemaId.ToString());
                if(clienteSistema == null)
                {
                    return BadRequest("Não há cliente do sistema cadastrado.");
                }
                if (haServicoAgendados != null && haServicoAgendados.Any())
                {
                   // var todosServicosJaAgendados = haServicoAgendados.Any(a => a.TipoServicoId == 1 || a.TipoServicoId == 2);
                    var cliente = await _unitOfWork.ClientesBarbeariaRepository.BuscarPorId(model.ClienteBarbeariaId.ToString());
                   
                    if (haServicoAgendados.Any(a=>a.TipoServicoId == model.TipoServicoId))
                    {
                        
                        return BadRequest($"Já há um agendamento para {cliente.NomeCliente}, para {haServicoAgendados.FirstOrDefault().DataAgendamento}");
                    }

                }
                else
                {
                    return BadRequest("Não há cliente cadastrao!");
                }

                string semana = model.DataAgendamento.ToString("dddd");
                CultureInfo cultura = new CultureInfo("pt-BR");
                string hora = model.DataAgendamento.ToString("HH:mm");
                var map = _mapper.Map<Agendamentos>(model);
                map.Dia = model.DataAgendamento.Day;
                map.Semana = semana.ToUpper();
                map.Mes = model.DataAgendamento.ToString(@"MMMM", new CultureInfo("PT-br")).ToUpper();
                map.Ano = model.DataAgendamento.Year;
                map.Hora = Convert.ToDateTime(hora);
                map.StatusId = (int)EnumStatus.Agendado;
                await _unitOfWork.AgendamentosRepository.Cadastrar(map);
                return Ok($"Hora agendanda com sucesso");
            }
            catch (Exception ex)
            {

                var httpContext = _httpContextAccessor.HttpContext;
                await ErrorLoggerService.LogErrorAsync(
                    _unitOfWork,
                    "CadastrarAgendamentos",
                    ex.Message,
                    null,
                    httpContext
                    );

                throw ex;
            }
        }
    }
}
