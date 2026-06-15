
using AutoMapper;
using fourfit.Domain.Entities;
using fourfit.Domain.Entities.Account;
using fourfit.Domain.Enumerables;
using fourfit.Domain.Intefaces;
using fourfit.WebApi.Academia.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Security.Cryptography.Xml;
using System.Text.Json;

namespace fourfit.WebApi.Academia.Controllers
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
                if (model == null)
                    return BadRequest(new { message = "Dados do perfil sao obrigatorios." });

                var mapper = _mapper.Map<Profiles>(model);

                var user = !string.IsNullOrWhiteSpace(model.UserId)
                    ? await _unitOfWork.UsuariosRepository.FindUserById(model.UserId)
                    : null;

                var userByEmail = !string.IsNullOrWhiteSpace(model.Email)
                    ? await _unitOfWork.UsuariosRepository.FindUserByNameAsync(model.Email)
                    : null;

                var usuarioDestino = user ?? userByEmail;
                if (usuarioDestino == null)
                    return BadRequest(new { message = "Nenhum usuario encontrado." });

                var perfisExistentes = await _unitOfWork.ProfilesRepository.BuscarPerfil(usuarioDestino.Email);
                if (perfisExistentes.Any())
                    return Conflict(new { message = "Perfil ja cadastrado para este usuario." });

                long enderecoId;
                if (model.EnderecoId == null || model.EnderecoId <= 0)
                {
                    enderecoId = await _unitOfWork.BaseRepository<ClientesEnderecos>().CadastrarComRetorno(
                        new ClientesEnderecos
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

                long? blobId = model.BlobId;
                if ((model.BlobId == null || model.BlobId <= 0) && !string.IsNullOrEmpty(model.Blobs))
                {
                    blobId = await _unitOfWork.BaseRepository<ClientesBlobs>().CadastrarComRetorno(
                        new ClientesBlobs
                        {
                            TipoBlobsId = (int)TipoBlobsEnum.Avatar,
                            Blobs = Convert.FromBase64String(model.Blobs)
                        });
                }

                var todas = await _unitOfWork.UserManagerRepository.GetAllRoles();
                var perfil = todas.FirstOrDefault(x => x.NormalizedName == ProfilesEnum.GUEST.ToString());
                string? roleId = model.RoleId;

                if (string.IsNullOrWhiteSpace(roleId))
                {
                    roleId = perfil?.Id;
                }

                if (string.IsNullOrWhiteSpace(roleId))
                {
                    var rolesUsuario = await _unitOfWork.UsuariosRepository.GetRoles(usuarioDestino);
                    var primeiraRoleUsuario = rolesUsuario.FirstOrDefault();

                    if (!string.IsNullOrWhiteSpace(primeiraRoleUsuario))
                    {
                        roleId = todas.FirstOrDefault(x => x.Name == primeiraRoleUsuario)?.Id;
                    }
                }

                mapper.BlobId = blobId;
                mapper.UserId = usuarioDestino.Id;
                mapper.RoleId = roleId;
                mapper.EnderecoId = enderecoId;
                mapper.DataCriacao = DateTime.Now;

                await _unitOfWork.BaseRepository<Profiles>().Cadastrar(mapper);
                return Ok(new { message = "Perfil criado com sucesso." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"Erro ao criar o perfil: {ex.InnerException?.Message ?? ex.Message}" });
            }

        }
        [HttpPost("CadastrarAvatar")]
        public async Task<IActionResult> CadastrarAvatar(CadastrarAvatarViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            try
            {
                if (string.IsNullOrWhiteSpace(model.Email))
                    return BadRequest(new { message = "E-mail do usuario e obrigatorio." });

                if (string.IsNullOrWhiteSpace(model.Blobs))
                    return BadRequest(new { message = "Imagem do avatar e obrigatoria." });

                byte[] avatarBytes;
                try
                {
                    avatarBytes = Convert.FromBase64String(model.Blobs);
                }
                catch (FormatException)
                {
                    return BadRequest(new { message = "Imagem do avatar em formato invalido." });
                }

                var usuario = await _unitOfWork.UsuariosRepository.FindUserByNameAsync(model.Email);
                if (usuario == null)
                    return NotFound(new { message = "Usuario nao encontrado." });

                var profile = await _unitOfWork.ProfilesRepository.BuscarPorUsuarioIdAsync(usuario.Id);
                if (profile == null)
                    return NotFound(new { message = "Perfil nao encontrado para o usuario." });

                if (profile.BlobId <= 0 || profile.BlobId == null)
                {
                    var blob = new ClientesBlobs
                    {
                        TipoBlobsId = (int)TipoBlobsEnum.Avatar,
                        Blobs = avatarBytes
                    };
                    var blobId = await _unitOfWork.BaseRepository<ClientesBlobs>().CadastrarComRetorno(blob);

                    profile.BlobId = blobId;
                    await _unitOfWork.ProfilesRepository.Atualizar(profile);
                    await _unitOfWork.CommitAsync();
                    return Ok(new { message= "Avatar cadastrado com sucesso." });
                }
                else
                {
                    var blobs = await _unitOfWork.BaseRepository<ClientesBlobs>().BuscarPorId(
                        profile.BlobId.Value);

                    if (blobs == null)
                    {
                        blobs = new ClientesBlobs
                        {
                            TipoBlobsId = (int)TipoBlobsEnum.Avatar,
                            Blobs = avatarBytes
                        };

                        var blobId = await _unitOfWork.BaseRepository<ClientesBlobs>().CadastrarComRetorno(blobs);
                        profile.BlobId = blobId;
                        await _unitOfWork.ProfilesRepository.Atualizar(profile);
                        await _unitOfWork.CommitAsync();
                        return Ok(new { message = "Avatar atualizado com sucesso." });
                    }

                    blobs.TipoBlobsId ??= (int)TipoBlobsEnum.Avatar;
                    blobs.Blobs = avatarBytes;
                    await _unitOfWork.BaseRepository<ClientesBlobs>().Atualizar(blobs);
                    await _unitOfWork.CommitAsync();
                    return Ok(new { message = "Avatar atualizado com sucesso." });
                }

                    

            }
            catch (Exception ex)
            {

                return BadRequest(new { message = $"Erro ao salvar avatar: {ex.InnerException?.Message ?? ex.Message}" });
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

                var perfis = result.ToList();
                var perfilPrincipal = perfis.FirstOrDefault();
                if (perfilPrincipal == null || string.IsNullOrWhiteSpace(perfilPrincipal.UserId))
                    return NotFound(new { message = "Perfil sem usuário vinculado." });

                var rolesExistente = (await _unitOfWork.UserManagerRepository.BuscarRolesPorUserId(perfilPrincipal.UserId)).ToList();
                var todasRoles = (await _unitOfWork.UserManagerRepository.GetAllRoles())?.ToList() ?? new List<Microsoft.AspNetCore.Identity.IdentityRole>();

                if (rolesExistente.Count > perfis.Count)
                {
                    foreach (var role in rolesExistente)
                    {
                        var roleEncontrada = todasRoles.FirstOrDefault(x => x.Name == role.RoleId);
                        if (roleEncontrada == null)
                            continue;

                        var profileComRole = perfis.FirstOrDefault(x => x.RoleId == roleEncontrada.Id);
                        if (profileComRole == null)
                        {
                            await _unitOfWork.ProfilesRepository.Cadastrar(new Profiles
                            {
                                UserId = perfilPrincipal.UserId,
                                CaminhoAvatar = null,
                                RoleId = roleEncontrada.Id,
                                EnderecoId = perfilPrincipal.EnderecoId,
                                BlobId = perfilPrincipal.BlobId,
                                GenerosId = perfilPrincipal.GenerosId

                            });

                            perfis = (await _unitOfWork.ProfilesRepository.BuscarPerfil(email)).ToList();
                        }
                    }
                }

                var listaRoles = perfis
                    .Select(x => x.Roles?.Name)
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Distinct()
                    .ToList();

                if (!listaRoles.Any())
                {
                    listaRoles = rolesExistente
                        .Select(x => x.RoleId)
                        .Where(x => !string.IsNullOrWhiteSpace(x))
                        .Distinct()
                        .ToList();
                }

                var lista = perfis.Select(x => new ProfilesResultado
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
                if (lista != null)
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
                if (profiles == null || profiles.Id <= 0)
                    return BadRequest(new { message = "O id do perfil e obrigatorio." });

                if (string.IsNullOrWhiteSpace(profiles.UserId))
                    return BadRequest(new { message = "O usuario do perfil e obrigatorio." });

                var existingProfile = await _unitOfWork.BaseRepository<Profiles>().BuscarPorId(profiles.Id);
                if (existingProfile == null)
                    return NotFound(new { message = "Perfil nao encontrado." });

                var existeUsuario = await _unitOfWork.UsuariosRepository.FindUserById(profiles.UserId);
                if (existeUsuario == null)
                    return NotFound(new { message = "Usuario nao encontrado." });

                existeUsuario.PrimeiroNome = profiles.PrimeiroNome;
                existeUsuario.UltimoNome = profiles.UltimoNome;
                existeUsuario.Email = profiles.Email;
                existeUsuario.UserName = profiles.Email;
                existeUsuario.NormalizedEmail = profiles.Email?.ToUpper();

                if (profiles.GenerosId.HasValue && profiles.GenerosId.Value > 0)
                    existeUsuario.GenerosId = (int?)profiles.GenerosId;

                await _unitOfWork.UsuariosRepository.UpdateUserAsync(existeUsuario);

                ClientesEnderecos endereco;

                if (profiles.EnderecoId.HasValue && profiles.EnderecoId.Value > 0)
                {
                    endereco = await _unitOfWork.BaseRepository<ClientesEnderecos>().BuscarPorId(profiles.EnderecoId.Value);

                    if (endereco == null)
                        return NotFound(new { message = "Endereco nao encontrado." });

                    endereco.Endereco = profiles.Endereco;
                    endereco.Numero = profiles.Numero;
                    endereco.Bairro = profiles.Bairro;
                    endereco.Cidade = profiles.Cidade;
                    endereco.Estado = profiles.Estado;

                    await _unitOfWork.BaseRepository<ClientesEnderecos>().Atualizar(endereco);
                }
                else
                {
                    var enderecoId = await _unitOfWork.BaseRepository<ClientesEnderecos>().CadastrarComRetorno(
                        new ClientesEnderecos
                        {
                            Endereco = profiles.Endereco,
                            Numero = profiles.Numero,
                            Bairro = profiles.Bairro,
                            Cidade = profiles.Cidade,
                            Estado = profiles.Estado
                        });

                    existingProfile.EnderecoId = enderecoId;
                }

                if (profiles.GenerosId.HasValue && profiles.GenerosId.Value > 0)
                {
                    var genero = await _unitOfWork.BaseRepository<Generos>().BuscarPorId(profiles.GenerosId.Value);
                    if (genero == null)
                        return BadRequest(new { message = "Genero informado nao existe." });

                    existingProfile.GenerosId = (int?)profiles.GenerosId;
                }

                await _unitOfWork.BaseRepository<Profiles>().Atualizar(existingProfile);
                await _unitOfWork.Save();

                return Ok(new { message = "Perfil atualizado com sucesso." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Erro interno ao atualizar o perfil: {ex.InnerException?.Message ?? ex.Message}" });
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
