using alcateiasolucoesemtecnologia.Domain.Entities;
using alcateiasolucoesemtecnologia.Domain.Entities.Account;
using alcateiasolucoesemtecnologia.Domain.Enumerables;
using alcateiasolucoesemtecnologia.Domain.Intefaces;
using alcateiasolucoesemtecnologia.WebApi.Barbearia.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Security.Cryptography.Xml;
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
                var email = await _unitOfWork.UsuariosRepository.FindUserByNameAsync(model.Email);
                if (user != null || email != null)
                {

                    //CADASTRAR ROLES EM CASO AINDA NÃO TENHA
                    var roles = await _unitOfWork.ProfilesRepository.BuscarPerfil(user?.Email);
                    if (roles == null || roles.Count() == 0 && user != null)
                    {
                        await _unitOfWork.UserManagerRepository.RegisterRolesToUser(roles.FirstOrDefault().UserId, model.RoleId);

                    }
                    long enderecoId = 0;
                    if (model.EnderecoId == null || model.EnderecoId <= 0)
                    {
                        enderecoId = await _unitOfWork.BaseRepository<ClientesEnderecos>().CadastrarComRetorno(new ClientesEnderecos
                        {
                            Endereco = model.Endereco,
                            Numero = model.Numero,
                            Bairro = model.Bairro,
                            Cidade = model.Cidade,
                            Estado = model.Estado,
                        });

                    }
                    else
                    {
                        enderecoId = (long)model.EnderecoId;
                    }
                    long? blobId = 0;
                    if ((model.BlobId == null || model.BlobId <= 0) && !string.IsNullOrEmpty(model.Blobs))
                    {
                        blobId = await _unitOfWork.BaseRepository<ClientesBlobs>().CadastrarComRetorno(new ClientesBlobs
                        {
                            TipoBlobsId = (int)TipoBlobsEnum.Avatar,
                            Blobs = Convert.FromBase64String(model.Blobs)
                        });
                    }
                    else
                    {
                        blobId = model.BlobId;
                    }
                    var todas = await _unitOfWork.UserManagerRepository.GetAllRoles();
                    var perfil = todas.FirstOrDefault(x => x.NormalizedName == ProfilesEnum.GUEST.ToString());
                    var userId = user?.Id ?? email?.Id;
                    //if (user != null && user.Id == null)
                    //    RolesId = email?.Id;
                    //else if (email != null && email.Id == null)
                    //    RolesId = user?.Id;

                    mapper.BlobId = blobId;
                    mapper.UserId = userId;
                    mapper.RoleId = perfil.Id;
                    mapper.EnderecoId = enderecoId;
                    mapper.DataCriacao = DateTime.Now;
                    await _unitOfWork.BaseRepository<Profiles>().Cadastrar(mapper);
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
        [HttpPost("CadastrarAvatar")]
        public async Task<IActionResult> CadastrarAvatar(CadastrarAvatarViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            try
            {
                var mapper = _mapper.Map<Profiles>(model);
                var usuario = await _unitOfWork.UsuariosRepository.FindUserByNameAsync(model.Email);
                if (usuario == null)
                    return NotFound("Usuário não encontrado.");

                var profile = await _unitOfWork.ProfilesRepository.BuscarPorUsuarioIdAsync(usuario.Id);
                if (profile == null)
                    return NotFound("Perfil não encontrado para o usuário.");

                if (profile.BlobId <= 0 || profile.BlobId == null)
                {
                    var blob = new ClientesBlobs
                    {
                        TipoBlobsId = (int)TipoBlobsEnum.Avatar,
                        Blobs = Convert.FromBase64String(model.Blobs)
                    };
                    var blobId = await _unitOfWork.BaseRepository<ClientesBlobs>().CadastrarComRetorno(blob);
                                        
                    mapper.BlobId = blobId;
                    mapper.UserId = profile?.UserId;
                    mapper.Id = profile.Id;
                    mapper.RoleId = profile.RoleId;
                    mapper.DataCriacao = DateTime.Now;
                    mapper.EnderecoId = profile.EnderecoId;
                    mapper.GenerosId = profile.GenerosId;

                    await _unitOfWork.ProfilesRepository.Atualizar(mapper);
                    await _unitOfWork.CommitAsync();
                    return Ok(new { message= "Avatar cadastrado com sucesso." });
                }
                else
                {
                    var blobs = new ClientesBlobs
                    {
                        Id = (long)profile.BlobId,
                        Blobs = Convert.FromBase64String(model.Blobs)
                    };
                    await _unitOfWork.BaseRepository<ClientesBlobs>().Atualizar(blobs);
                    await _unitOfWork.CommitAsync();
                    return Ok(new { message = "Avatar atualizado com sucesso." });
                }

                    

            }
            catch (Exception)
            {

                throw;
            }
        }

        [HttpPut("AlterarEndereco")]
        public async Task<IActionResult> AlterarEndereco(AtualizarEnderecoClienteViewModel model)
        {
            try
            {
                if (model.Email == null)
                    throw new Exception("E-mail nao econtrado");

                var user = await _unitOfWork.UsuariosRepository.FindUserByNameAsync(model.Email);

                var profile = await _unitOfWork.ProfilesRepository.BuscarPorId(user.Id);


                await _unitOfWork.BaseRepository<ClientesEnderecos>().Atualizar(new ClientesEnderecos
                {
                    Id = (long)profile.EnderecoId,
                    Endereco = model.Endereco,
                    Numero = model.Numero,
                    Bairro = model.Bairro,
                    Cidade = model.Cidade,
                    Estado = model.Estado
                });
                await _unitOfWork.CommitAsync();

                return Ok(new { message = "Endereço atualizado com sucesso!" });

            }
            catch (Exception)
            {

                throw;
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
                if (result.Count() <= 0)
                    return NotFound("Perfil não existe");

                var rolesExistente = await _unitOfWork.UserManagerRepository.BuscarRolesPorUserId(result.FirstOrDefault().UserId);

                if (rolesExistente.Count() > result.Count())
                {

                    foreach (var role in rolesExistente)
                    {

                        var roles = result.FirstOrDefault(x => x.Roles.Name.ToString() == role.RoleId);
                        if (roles == null)
                        {
                            var todasRoles = await _unitOfWork.UserManagerRepository.GetAllRoles();

                            var roleEncontrada = todasRoles.FirstOrDefault(x => x.Name == role.RoleId);

                            await _unitOfWork.ProfilesRepository.Cadastrar(new Profiles
                            {
                                UserId = result.FirstOrDefault().UserId,
                                CaminhoAvatar = null,
                                RoleId = roleEncontrada.Id,
                                EnderecoId = result.FirstOrDefault().EnderecoId,
                                BlobId = result.FirstOrDefault().BlobId,
                                GenerosId = result.FirstOrDefault().GenerosId

                            });

                            result = await _unitOfWork.ProfilesRepository.BuscarPerfil(email);
                        }
                    }
                }

                var listaRoles = new List<string>();
                foreach (var role in result)
                {
                    listaRoles.Add(role.Roles.Name);
                }
                var lista = result.Select(x => new ProfilesResultado
                {
                    Id = x.Id,
                    UserId = x.UserId,
                    Nome = x.Usuarios != null ? $"{x.Usuarios.PrimeiroNome}".Trim() : "Não informado",
                    UltimoNome = x.Usuarios != null ? $"{x.Usuarios.UltimoNome}".Trim() : "Não informado",
                    Email = x.Usuarios?.Email ?? "Não informado",
                    Avatar = x.ClientesBlobs?.Blobs,
                    Roles = listaRoles,//x.Roles?.Name != null ? new List<string> { x.Roles.Name } : new List<string>(),
                    RoleId = x.RoleId,
                    EnderecoId = x.EnderecoId ?? 0,
                    Endereco = x.ClientesEnderecos?.Endereco ?? "Não informado",
                    Numero = x.ClientesEnderecos?.Numero ?? 0,
                    Bairro = x.ClientesEnderecos?.Bairro ?? "Não informado",
                    Cidade = x.ClientesEnderecos?.Cidade ?? "Não informado",
                    Estado = x.ClientesEnderecos?.Estado ?? "Não informado",
                    GeneroId = x.GenerosId ?? 0,
                    Genero = x.GenerosId == 1 ? "Masculino" :
                             x.GenerosId == 2 ? "Feminino" :
                             x.GenerosId == 3 ? "Outros" :
                             "Não informado"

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
                if (profiles.Id == 0)
                    return BadRequest(new { message = "O Id não pode ser nulo ou vazio." });

                var existingProfile = await _unitOfWork.BaseRepository<Profiles>().BuscarPorId(profiles.Id.ToString());

                if (existingProfile == null)
                    return NotFound(new { message = "Perfil não encontrado." });

                var existeUsuario = await _unitOfWork.UsuariosRepository.FindUserById(profiles.UserId);

                if (existeUsuario == null)
                    return NotFound(new { message = "Usuário não encontrado." });

                // Atualiza Identity
                existeUsuario.PrimeiroNome = profiles.PrimeiroNome;
                existeUsuario.UltimoNome = profiles.UltimoNome;
                existeUsuario.Email = profiles.Email;
                existeUsuario.UserName = profiles.Email;
                existeUsuario.NormalizedEmail = profiles.Email?.ToUpper();
                existeUsuario.GenerosId = (int?)profiles.GenerosId;

                await _unitOfWork.UsuariosRepository.UpdateUserAsync(existeUsuario);

                var existeEndereco = await _unitOfWork.BaseRepository<ClientesEnderecos>().BuscarPorId(profiles.EnderecoId.ToString());

                if (existeEndereco == null)
                    return NotFound(new { message = "Endereço não existe." });

                existeEndereco.Id = (long)profiles.EnderecoId;
                existeEndereco.Endereco = profiles.Endereco;
                existeEndereco.Numero = profiles.Numero;
                existeEndereco.Bairro = profiles.Bairro;
                existeEndereco.Cidade = profiles.Cidade;
                existeEndereco.Estado = profiles.Estado;

                await _unitOfWork.BaseRepository<ClientesEnderecos>().Atualizar(existeEndereco);

                var existeGeneros = await _unitOfWork.BaseRepository<Generos>().BuscarPorId(profiles.GenerosId.ToString());

                if (existeGeneros != null)
                {
                    existingProfile.GenerosId = (int?)profiles.GenerosId;
                    await _unitOfWork.BaseRepository<Profiles>().Atualizar(existingProfile);
                }

                await _unitOfWork.Save();

                return Ok(new { message = "Perfil atualizado com sucesso." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Erro interno ao buscar o perfil: {ex.InnerException?.Message ?? ex.Message}" });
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
                if (profile == null)
                {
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
        [HttpGet("BuscarAvatar")]
        public async Task<ActionResult> BuscarAvatar(string email)
        {
            try
            {
                var result = await _unitOfWork.ProfilesRepository.BuscarAvatar(email);

                if (result != null)
                {
                    return Ok(result);
                }
                else
                {
                    return NoContent();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }


    }
}
