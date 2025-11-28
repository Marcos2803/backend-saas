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

                var endereco = _mapper.Map<EnderecoEstabelecimentos>(ViewModel.EnderecoEstabelecimentos);

                int enderecoId = await _unitOfWork.EnderecoEstabelecimentoRepository.CadastrarRetornoId(endereco); ;

                if (enderecoId <= 0)
                    return BadRequest(new { mensagem = "Nenhum endereço foi cadastrado" });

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
        [HttpGet("ObterEstabelecimentoPorId")]
        public async Task<IActionResult> ObterEstabelecimentoPorId(int EstabelecimentoId)
        {
            try
            {
                var estabelecimento = await _unitOfWork.EstabelecimentosRepository.BuscarPorId(EstabelecimentoId);
                if (estabelecimento == null)
                    return BadRequest(new { messagem = "Nenhum estabelecimento encontrado." });

                var endereco = await _unitOfWork.EnderecoEstabelecimentoRepository.BuscarPorId(estabelecimento.EnderecoEstabelecimentosId);
                if (endereco == null)
                    return BadRequest(new { messagem = "Nenhum endereço do estabelecimento foi encontrado." });

                var resultado = new Estabelecimentos
                {
                    EstabelecimentoId = estabelecimento.EstabelecimentoId,
                    NomeFantasia = estabelecimento.NomeFantasia,
                    RazaoSocial = estabelecimento.RazaoSocial,
                    CNPJ = estabelecimento.CNPJ,
                    Telefone = estabelecimento.Telefone,
                    Email = estabelecimento.Email,
                    EmpresaId = estabelecimento.EmpresaId,
                    Ativo = estabelecimento.Ativo,
                    EnderecoEstabelecimentos = new EnderecoEstabelecimentos
                    {
                        Id = endereco.Id,
                        Cep = endereco.Cep,
                        Rua = endereco.Rua,
                        Numero = endereco.Numero,
                        Bairro = endereco.Bairro,
                        Cidade = endereco.Cidade,
                        Estado = endereco.Estado,

                    },
                   
                };

                return Ok(resultado);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message, "Erro ao buscar o estabelecimento pelo EstabelecimentoId.");
                await _logsErrorRepository.Register(new LogsError
                {
                    DataLog = DateTime.Now,
                    Message = ex.Message
                });
                return StatusCode(500, "Erro interno no servidor.");
            }
        }
        [HttpPut("AlterarDadosEstabelecimento")]
        public async Task<IActionResult> AlterarDadosEstabelecimento(EstabelecimentoViewModel model)
        {
           
            try
            {
                // Buscar estabelecimento
                var estabecimento = await _unitOfWork.EstabelecimentosRepository.BuscarPorId(model.EstabelecimentoId);
                if (estabecimento == null)
                    return BadRequest("Nenhum estabelecimento encontrado");

                // Buscar endereço
                var endereco = await _unitOfWork.EnderecoEstabelecimentoRepository.BuscarPorId(estabecimento.EnderecoEstabelecimentosId);
                if (endereco == null)
                    return BadRequest("Nenhum endereço encontrado");

               

                _mapper.Map(model.EnderecoEstabelecimentos, endereco);
                await _unitOfWork.EnderecoEstabelecimentoRepository.Atualizar(endereco);

                _mapper.Map(model, estabecimento);
                await _unitOfWork.EstabelecimentosRepository.Atualizar(estabecimento);
                              
                await _unitOfWork.CommitAsync();
                //await transaction.CommitAsync();

                return Ok("Estabelecimento atualizado com sucesso");

            }
            catch (Exception ex)
            {
               // await transaction.RollbackAsync();
                _logger.LogError(ex.Message, "Erro ao alterar os dados do Estabelecimento");
                await _logsErrorRepository.Register(new LogsError
                {
                    DataLog = DateTime.Now,
                    Message = ex.Message
                });
                return StatusCode(500, "Erro interno no servidor.");
            }
        }
        [HttpPut("AtivarInativar")]
        public async Task<IActionResult> AtivarInativar(int EstabelecimentoId, bool Ativo)
        {
            try
            {
                var estabecimento = await _unitOfWork.EstabelecimentosRepository.BuscarPorId(EstabelecimentoId);
                if (estabecimento == null)
                    return BadRequest("Nenhum estabelecimento encontrado");

                estabecimento.Ativo = Ativo;
                await _unitOfWork.EstabelecimentosRepository.Atualizar(estabecimento);
                await _unitOfWork.CommitAsync();
                var resultado = Ativo ? "Ativado" : "Inativado";
                return Ok($"Estabelecimento {resultado} com sucesso.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message, "Erro ao Ativar ou Inativar o Estabelecimento");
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
