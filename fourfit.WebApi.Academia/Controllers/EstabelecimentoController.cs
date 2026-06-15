using AutoMapper;
using fourfit.Domain.Entities;
using fourfit.Domain.Intefaces;
using fourfit.WebApi.Academia.ViewModels.Empresas;
using Microsoft.AspNetCore.Mvc;

namespace fourfit.WebApi.Academia.Controllers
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

                mapper.AtualizarDados(
                    ViewModel.NomeFantasia,
                    ViewModel.RazaoSocial,
                    ViewModel.CNPJ,
                    ViewModel.Telefone,
                    ViewModel.Email,
                    ViewModel.EmpresaId);
                mapper.DataCriacao = DateTime.Now;
                mapper.DefinirStatus(true);
                mapper.DefinirEndereco(enderecoId);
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

                var resultado = new EstabelecimentoViewModel
                {
                    EstabelecimentoId = estabelecimento.EstabelecimentoId,
                    NomeFantasia = estabelecimento.NomeFantasia,
                    RazaoSocial = estabelecimento.RazaoSocial,
                    CNPJ = estabelecimento.CNPJ,
                    Telefone = estabelecimento.Telefone,
                    Email = estabelecimento.Email,
                    EmpresaId = estabelecimento.EmpresaId,
                    EnderecoEstabelecimentos = new EnderecoEstabelecimentoViewModel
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

        [HttpGet("ObterAtivos")]
        public async Task<IActionResult> ObterAtivos()
        {
            try
            {
                var estabelecimentos = await _unitOfWork.EstabelecimentosRepository.BuscarAtivosAsync();

                var resultado = estabelecimentos.Select(estabelecimento => new
                {
                    id = estabelecimento.EstabelecimentoId,
                    nomeFantasia = estabelecimento.NomeFantasia,
                    cidade = estabelecimento.EnderecoEstabelecimentos?.Cidade,
                    estado = estabelecimento.EnderecoEstabelecimentos?.Estado,
                    descricao = string.Join(" - ",
                        new[]
                        {
                            estabelecimento.EnderecoEstabelecimentos?.Cidade,
                            estabelecimento.EnderecoEstabelecimentos?.Estado
                        }.Where(x => !string.IsNullOrWhiteSpace(x)))
                });

                return Ok(resultado);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao listar estabelecimentos ativos.");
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

                estabecimento.AtualizarDados(
                    model.NomeFantasia,
                    model.RazaoSocial,
                    model.CNPJ,
                    model.Telefone,
                    model.Email,
                    model.EmpresaId);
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

                estabecimento.DefinirStatus(Ativo);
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
