using alcateiasolucoesemtecnologia.Domain.Entities;
using alcateiasolucoesemtecnologia.Domain.Intefaces;
using alcateiasolucoesemtecnologia.Domain.Messages;
using alcateiasolucoesemtecnologia.WebApi.Barbearia.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace alcateiasolucoesemtecnologia.WebApi.Barbearia.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class GerenciamentoCliente : ControllerBase
    {
        private readonly IClientesSistemaRepository _clientesSistemaRepository;
        private readonly IMapper _mapper;

        public GerenciamentoCliente(IClientesSistemaRepository clientesSistemaRepository, IMapper mapper)
        {
            _clientesSistemaRepository = clientesSistemaRepository;
            _mapper = mapper;
        }

        [HttpGet]
        [Route("Gerenciamento")]
        public async Task<IActionResult> Gerenciamento()
        {
            var resultado = await _clientesSistemaRepository.GetAll();
            if (!resultado.Any())  
             return NoContent();

            var dto = resultado.Select(c => new ClienteSistemaDto
            {
                Id = c.Id,
                NomeFantasia = c.NomeFantasia,
                Email = c.Email,
                NomeProprietario = c.NomeProprietario,
                DataCadastro = c.DataCadastro,
                ClienteSistemaUsuario = c.ClienteSistemaUsuarios!=null ? new ClienteSistemaUsuariosDto
                {
                    UserId = c.ClienteSistemaUsuarios.FirstOrDefault().UserId,
                    PrimeiroNome = c.ClienteSistemaUsuarios?.FirstOrDefault().Usuarios.PrimeiroNome,
                    UltimoNome = c.ClienteSistemaUsuarios?.FirstOrDefault().Usuarios.UltimoNome
                }:null
            });

            return Ok(dto);
            
        }
        [HttpPost]
        [Route("Cadastrar")]
        public async Task<IActionResult> Cadastrar(ClientesSistemaViewModel viewModel)
        {
            try
            {
                var map = _mapper.Map<ClientesSistema>(viewModel);
                map.DataCadastro = DateTime.Now;
                await _clientesSistemaRepository.Cadastrar(map);
                return Ok(SuccessMessage.Success);
            }
            catch (Exception ex)
            {

                throw new Exception($"Error, {ex.Message}");
            }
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
