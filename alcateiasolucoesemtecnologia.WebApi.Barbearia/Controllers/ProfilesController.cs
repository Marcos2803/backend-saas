using alcateiasolucoesemtecnologia.Domain.Entities;
using alcateiasolucoesemtecnologia.Domain.Entities.Account;
using alcateiasolucoesemtecnologia.Domain.Enumerables;
using alcateiasolucoesemtecnologia.Domain.Intefaces;
using alcateiasolucoesemtecnologia.WebApi.Barbearia.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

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
                    if (roles == null || roles.Count() == 0)
                        return BadRequest(new { message = "Nenhum papel encontrado para o usuário! Primeiro adicione um papel." });

                    long enderecoId = await _unitOfWork.BaseRepository<ClientesEnderecos>().CadastrarComRetorno(new ClientesEnderecos
                    {
                        Endereco = model.Endereco,
                        Bairro = model.Bairro,
                        Numero = model.Numero,
                        Cidade = model.Cidade,
                        Estado = model.Estado
                    });
                    long blobId = await _unitOfWork.BaseRepository<ClientesBlobs>().CadastrarComRetorno(new ClientesBlobs
                    {
                        TipoBlobsId = (int)TipoBlobsEnum.Avatar,
                        Blobs = Convert.FromBase64String(model.Blobs)
                    });
                    mapper.BlobId = blobId;
                    mapper.EnderecoId = enderecoId;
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
        public async Task<IActionResult> ObterProfiles(string email)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(email))
                {
                    return BadRequest(new { message = "O UserId não pode ser nulo ou vazio." });
                }
                var result = await _unitOfWork.ProfilesRepository.BuscarPerfil(email);
                var listaRoles = new List<string>();
                foreach (var role in result)
                {
                    listaRoles.Add(role.Roles.Name);
                }
                var lista = result.Select(x => new ProfilesResultado
                {
                    Id = x.Id,
                    Nome = x.Usuarios != null ? $"{x.Usuarios.PrimeiroNome} {x.Usuarios.UltimoNome}".Trim() : "Não informado",
                    Email = x.Usuarios?.Email ?? "Não informado",
                    Avatar = x.ClientesBlobs?.Blobs,
                    Roles = listaRoles,//x.Roles?.Name != null ? new List<string> { x.Roles.Name } : new List<string>(),
                    Endereco = x.ClientesEnderecos?.Endereco ?? "Não informado",
                    Numero = x.ClientesEnderecos?.Numero ?? 0,
                    Bairro = x.ClientesEnderecos?.Bairro ?? "Não informado",
                    Cidade = x.ClientesEnderecos?.Cidade ?? "Não informado",
                    Genero = x.Generos != null ? $"{x.Generos.Name}".Trim() : "Não informado"

                }).FirstOrDefault();
                if (result != null)
                {
                    return Ok(lista);
                }
                else
                {
                    return NoContent();
                }



            }
            catch (JsonException jsonEx)
            {
                // Trata erros de JSON inválido
                return BadRequest(new { message = $"Erro ao processar o perfil: {jsonEx.Message}" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Erro interno ao buscar o perfil: {ex.Message}" });
                throw new Exception(ex.Message);
            }

        }
        [HttpPut("Atualizar")]
        public async Task<IActionResult> Atualizar(ProfilesViewModel profiles)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(profiles.Id.ToString()))
                {
                    return BadRequest(new { message = "O Id não pode ser nulo ou vazio." });

                }
               
                var existingProfile = await _unitOfWork.BaseRepository<Profiles>().BuscarPorId(profiles.Id.ToString());
                
                if (existingProfile != null)
                {
                        var existeUsuario = await _unitOfWork.UsuariosRepository.FindUserById(profiles.UserId);

                    if (existeUsuario != null)
                    {
                        //Atualiza tabela Identity AspNetUsers
                        
                        existeUsuario.PrimeiroNome = profiles.PrimeiroNome;
                        existeUsuario.UltimoNome = profiles.UltimoNome;
                        existeUsuario.Email = profiles.Email;
                        existeUsuario.UserName = profiles.Email;
                        existeUsuario.NormalizedEmail = profiles.Email;
                        existeUsuario.GenerosId = (int?)profiles.GenerosId;

                        await _unitOfWork.UsuariosRepository.UpdateUserAsync(existeUsuario);
                    }
                    else
                    {
                        return NotFound(new { message = "Usuário não encontrado." });
                    }

                    var existeEndereco = await _unitOfWork.BaseRepository<ClientesEnderecos>().BuscarPorId(Convert.ToString(profiles.EnderecoId));
                    if (existeEndereco != null) {

                        await _unitOfWork.BaseRepository<ClientesEnderecos>().Atualizar(new ClientesEnderecos
                        {
                            Endereco = profiles.Endereco,
                            Numero = profiles.Numero,
                            Bairro = profiles.Bairro,
                            Cidade = profiles.Cidade,
                            Estado = profiles.Estado,
                        });

                    }
                    else
                    {
                        return NotFound(new { message = "Endereço não existe." });
                    }

                }
                else
                {
                    return NotFound(new { message = "Perfil não encontrado." });
                }
                                  
               
                if (profiles.BlobId.HasValue)
                {
                    existingProfile.BlobId = profiles.BlobId;
                }
                if (!string.IsNullOrWhiteSpace(profiles.RoleId))
                {
                    existingProfile.RoleId = profiles.RoleId;
                }

                if (profiles.EnderecoId.HasValue)
                {
                    existingProfile.EnderecoId = profiles.EnderecoId;
                }
                //var mapper = _mapper.Map<Profiles>(profiles);
                
               
                await _unitOfWork.BaseRepository<Profiles>().Atualizar(existingProfile);
                await _unitOfWork.Save();

                return Ok(new { message = "Perfil atualizado com sucesso." });

            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Erro interno ao buscar o perfil: {ex.Message}" });
                throw;
            }
        }
        [HttpDelete("Deletar")]
        public async Task<IActionResult> Deletar(int? Id)
        {
            try
            {
                if (Id == 0 || Id == null)
                {
                    return BadRequest(new { message = "O Id não pode ser nulo" });

                }

                var profile = await _unitOfWork.BaseRepository<Profiles>().BuscarPorId(Id.ToString());
                if (profile == null) {
                    return NotFound(new { message = "Nenhum registro encontrado" });
                }
                await _unitOfWork.BaseRepository<Profiles>().Excluir(profile.Id);
                return Ok($"{Id} Excluido com sucesso");
            }
            catch (Exception ex)
            {

                return StatusCode(500, new { message = $"Erro interno ao buscar o perfil: {ex.Message}" });
                throw new Exception(ex.Message);
            }

        }

    }
}
