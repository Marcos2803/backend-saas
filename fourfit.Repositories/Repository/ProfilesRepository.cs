
using fourfit.Domain.Entities;
using fourfit.Domain.Entities.Account;
using fourfit.Domain.Intefaces;
using fourfit.Infra.Data.Contexto;
using fourfit.Repositories.Repository.Base;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace fourfit.Repositories.Repository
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
                if (string.IsNullOrWhiteSpace(email))
                    return Enumerable.Empty<AvatarCliente>();

                var normalizedEmail = email.Trim().ToUpper();
                var response = await _dataContexto.Set<Profiles>()
                    .Include(profile => profile.Usuarios)
                    .Include(profile => profile.ClientesBlobs)
                    .Where(profile =>
                        profile.Usuarios != null &&
                        profile.Usuarios.Email != null &&
                        profile.Usuarios.Email.ToUpper() == normalizedEmail)
                    .AsNoTracking()
                    .ToListAsync();

                return response.Select(profile => new AvatarCliente
                {
                    Avatar = profile.ClientesBlobs?.Blobs,
                    Id = profile.Id,
                    NomeCompleto = profile.Usuarios == null
                        ? null
                        : $"{profile.Usuarios.PrimeiroNome} {profile.Usuarios.UltimoNome}".Trim(),
                    Email = profile.Usuarios?.Email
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
                    .Include(g => g.Generos)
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
