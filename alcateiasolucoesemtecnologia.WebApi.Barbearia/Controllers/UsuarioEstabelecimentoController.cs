using alcateiasolucoesemtecnologia.Domain.Entities;
using alcateiasolucoesemtecnologia.Domain.Intefaces;
using alcateiasolucoesemtecnologia.Domain.Intefaces.Base;
using alcateiasolucoesemtecnologia.WebApi.Barbearia.ViewModels.Empresas;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography.Xml;

namespace alcateiasolucoesemtecnologia.WebApi.Barbearia.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class UsuarioEstabelecimentoController : ControllerBase
    {
        private readonly IUsuarioEstabelecimentoRepository _usuarioEstabelecimentoRepository;
        private readonly ILogger<UsuarioEstabelecimentoController> _logger;
        private readonly IMapper _mapper;
        private readonly ILogsErrorRepository _logsErrorRepository;

        public UsuarioEstabelecimentoController(
            IUsuarioEstabelecimentoRepository usuarioEstabelecimentoRepository, 
            ILogger<UsuarioEstabelecimentoController> logger, 
            IMapper mapper,
            ILogsErrorRepository logsErrorRepository
            )
        {
            _usuarioEstabelecimentoRepository = usuarioEstabelecimentoRepository;
            _logger = logger;
            _mapper = mapper;
            _logsErrorRepository = logsErrorRepository;
        }

        [HttpPost("Cadastrar")]
        public async Task<IActionResult> Cadastrar(UsuarioEstabelecimentoViewModel usuarioEstabelecimentoViewModel)
        {
             var mapper = _mapper.Map<UsuarioEstabelecimento>(usuarioEstabelecimentoViewModel);
            try
            {
                await _usuarioEstabelecimentoRepository.Cadastrar(mapper);
                return Ok("Usuario adicionado com sucesso.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao adicionar usuario no estabeleciomento.");
                await _logsErrorRepository.Register(new LogsError
                {
                    DataLog = DateTime.Now,
                    Message = ex.Message
                });
                throw new Exception(ex.Message);
            }
        }
    }
}
