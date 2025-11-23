using alcateiasolucoesemtecnologia.Domain.Entities;
using alcateiasolucoesemtecnologia.Domain.Intefaces;
using alcateiasolucoesemtecnologia.WebApi.Barbearia.ViewModels.Empresas;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace alcateiasolucoesemtecnologia.WebApi.Barbearia.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class EstabelecimentoController : ControllerBase
    {
        private readonly ILogger<EstabelecimentoController> _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogsErrorRepository _logsErrorRepository;
        private readonly IMapper _mapper;

        public EstabelecimentoController(ILogger<EstabelecimentoController> logger, IUnitOfWork unitOfWork,
            ILogsErrorRepository logsErrorRepository,
            IMapper mapper)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _logsErrorRepository = logsErrorRepository;
            _mapper = mapper;
        }
        [HttpPost("Cadastrar")]
        public async Task<IActionResult> Cadastrar(EstabelecimentoViewModel ViewModel)
        {
             //using var transaction = await _unitOfWork.BeginTransactionAsync();
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);
               
                var mapper = _mapper.Map<Estabelecimentos>(ViewModel);

                var endereco = _mapper.Map<EnderecoEstabelecimentos>(ViewModel.EnderecoEstabelecimento);

                int enderecoId = await _unitOfWork.EnderecoEstabelecimentoRepository.CadastrarRetornoId(endereco); ;
             
                if (enderecoId <= 0)
                    return BadRequest(new {mensagem = "Nenhum endereço foi cadastrado"});

                mapper.DataCriacao = DateTime.Now;
                mapper.DataAt = DateTime.Now;
                mapper.Ativo = true;
                mapper.EnderecoEstabelecimentosId = (int)enderecoId;
                await _unitOfWork.EstabelecimentosRepository.Cadastrar(mapper);

                return Ok("Estabelecimento cadastrado com sucesso.");


            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao cadastrar o estabelecimento.");
                await _logsErrorRepository.Register(new LogsError
                {
                    DataLog = DateTime.Now,
                    Message = ex.Message
                });
                return StatusCode(500, "Erro interno no servidor.");
            }
        }
    }
}
