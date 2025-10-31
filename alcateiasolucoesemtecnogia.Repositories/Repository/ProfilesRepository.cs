using alcateiasolucoesemtecnoliga.Infra.Data.Contexto;
using alcateiasolucoesemtecnologia.Domain.Entities;
using alcateiasolucoesemtecnologia.Domain.Entities.Account;
using alcateiasolucoesemtecnologia.Domain.Intefaces;
using alcateiasolucoesemtecnologia.Repositories.Repository.Base;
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

        public async Task<IEnumerable<AvatarCliente>> BuscarAvatar(string email)
        {
            try
            {
                var response = await _dataContexto.Set<AvatarCliente>()
                    .FromSqlRaw("EXEC SpBuscarAvatarCliente @Email = {0}", email)
                    .ToListAsync();

                return response.Select(x => new AvatarCliente
                {
                    Avatar = x.Avatar,
                    Id = x.Id,
                    NomeCompleto = x.NomeCompleto,
                    Email = x.Email
                });

            }
            catch (Exception ex)
            {

                throw;
            }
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


                //var response = await _dataContexto.Set<Profiles>()
                //                        .FromSqlRaw("SpBuscarPerfil @Email = {0}", email).ToListAsync();

                //var response = await (
                //    from profile in _dataContexto.Set<Profiles>()
                //        .Include(p => p.Roles)
                //        .Include(p => p.ClientesEnderecos)
                //        .Include(p => p.ClientesBlobs)
                //    from usuario in _dataContexto.Set<Usuarios>()
                //        .Where(u => u.Id == profile.UserId && u.Email == email)
                //        .DefaultIfEmpty() // LEFT JOIN
                //    select profile
                //).ToListAsync();


                if (response != null && response.Any())
                {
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

        public async Task<Profiles> BuscarPorUsuarioIdAsync(string UserId)
        {
            if (string.IsNullOrWhiteSpace(UserId))
                throw new ArgumentException("O ID do usuário não pode ser nulo ou vazio.", nameof(UserId));

            try
            {
                return await _dataContexto.Profiles.AsNoTracking().FirstOrDefaultAsync(p => p.UserId == UserId);
            }
            catch (Exception ex)
            {
                
                throw new InvalidOperationException($"Erro ao buscar o perfil do usuário {UserId}.", ex);
            }
        }

        public async Task<string> CadastrarProfile(Profiles profile)
        {
            try
            {
                await _dataContexto.Profiles.AddAsync(profile);
                return "Profile cadastrada com sucesso!";
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }
    }
}
