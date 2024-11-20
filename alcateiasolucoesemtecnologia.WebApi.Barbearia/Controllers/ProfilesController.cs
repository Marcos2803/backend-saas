using alcateiasolucoesemtecnologia.Domain.Entities;
using alcateiasolucoesemtecnologia.Domain.Entities.Account;
using alcateiasolucoesemtecnologia.Domain.Intefaces;
using alcateiasolucoesemtecnologia.WebApi.Barbearia.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace alcateiasolucoesemtecnologia.WebApi.Barbearia.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ProfilesController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ProfilesController(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        [HttpPost("Cadastrar")]
        public async Task<IActionResult> Cadastrar(ProfilesViewModel model)
        {
            try
            {
                var mapper = _mapper.Map<Profiles>(model);

                var user = await _unitOfWork.UsuariosRepository.FindUserById(model.UserId);
                if (user != null)
                {
                    var roles = await _unitOfWork.UsuariosRepository.GetRoles(user);
                    mapper.Roles = (List<string>?)roles;
                    await _unitOfWork.BaseRepository<Profiles>().Cadastrar(mapper);
                    await _unitOfWork.Save();
                    return Ok(new { message = "Perfil criado com sucesso." });
                }
                else
                {
                    return BadRequest(new { message = "Nenhum usuário encontrao" });
                }
                
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"Erro ao criar o perfil: {ex.Message}" });
                throw new Exception(ex.Message);
            }
            
        }

        [HttpGet("ObterProfiles")]
        public async Task<IActionResult> ObterProfiles(string UserId)
        {
            try
            {

                //var result = await _unitOfWork.BaseRepository<Profiles>().BuscarPorId(UserId);
                // var roles = await _unitOfWork.BaseRepository<IdentityRole>().BuscarPorId(result.UserId);
                // result.Roles = new Roles
                // {
                //     Name = roles.Name
                // };
                // if (result != null)
                // {
                //     return Ok(result);
                // }
                // else
                // {
                //     return NotFound(new { message = "Nenhum resultado encontado" });
                // }
                return Ok();
               
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"Erro ao criar o perfil: {ex.Message}" });
                throw new Exception(ex.Message);
            }

        }
    }
}
