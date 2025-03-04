using alcateiasolucoesemtecnoliga.Infra.Data.Contexto;
using alcateiasolucoesemtecnologia.Domain.Entities;
using alcateiasolucoesemtecnologia.Domain.Entities.Account;
using alcateiasolucoesemtecnologia.Domain.Intefaces;
using alcateiasolucoesemtecnologia.Repositories.Repository.Base;
using Azure;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace alcateiasolucoesemtecnologia.Repositories.Repository
{
    class ProfilesRepository : BaseRepository<Profiles>, IProfilesRepository
    {
        private readonly DataContexto _dataContexto;

        public ProfilesRepository(DataContexto dataContexto) : base(dataContexto)
        {
            _dataContexto = dataContexto;
        }

        public async Task<IEnumerable<Profiles>> BuscarPerfil(string email)
        {
            try
            {

                var response = await _dataContexto.Set<Profiles>()
                    .Include(u => u.Usuarios)
                    .Include(r => r.Roles)
                    .Include(e => e.ClientesEnderecos)
                    .Include(b => b.ClientesBlobs)
                    .Where(u => u.Usuarios.Email == email).ToListAsync();

                //var response = await (from u in _dataContexto.Usuarios
                //                      join p in _dataContexto.Set<Profiles>() on u.Id equals p.UserId into profileGroup
                //                      from p in profileGroup.DefaultIfEmpty() // RIGHT JOIN equivalente
                //                      join ur in _dataContexto.UserRoles on u.Id equals ur.UserId into userRolesGroup
                //                      from ur in userRolesGroup.DefaultIfEmpty() // LEFT JOIN equivalente
                //                      join r in _dataContexto.Roles on ur.RoleId equals r.Id into rolesGroup
                //                      from r in rolesGroup.DefaultIfEmpty() // LEFT JOIN equivalente
                //                      join e in _dataContexto.ClientesEnderecos on p.EnderecoId equals e.Id into enderecosGroup
                //                      from e in enderecosGroup.DefaultIfEmpty() // LEFT JOIN equivalente
                //                      join b in _dataContexto.ClientesBlobs on p.BlobId equals b.Id into blobsGroup
                //                      from b in blobsGroup.DefaultIfEmpty() // LEFT JOIN equivalente
                //                      where u.Email == email
                //                      select new
                //                      {
                //                          UsuarioId = u.Id,
                //                          Nome = u.PrimeiroNome,
                //                          Email = u.Email,
                //                          Role = r.Name,
                //                          Endereco = e != null ? e.Endereco : null,
                //                          Numero = e! != null ? e!.Numero : 0,
                //                          Blob = b != null ? b.Blobs : null
                //                      }).ToListAsync();



                if (response != null && response.Any()) {
                    return (IEnumerable<Profiles>)response;
                }
                else
                {
                    return Enumerable.Empty<Profiles>();
                }
                

            }
            catch (JsonException jsonEx)
            {
                Console.WriteLine($"Erro de JSON ao buscar perfil: {jsonEx.Message}");
                throw new Exception($"Erro ao desserializar o perfil: {jsonEx.Message}", jsonEx);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao buscar o perfil: {ex.Message}", ex);
            }
        }
    }
}
