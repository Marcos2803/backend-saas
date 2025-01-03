using alcateiasolucoesemtecnoliga.Infra.Data.Contexto;
using alcateiasolucoesemtecnologia.Domain.Entities.Account;
using alcateiasolucoesemtecnologia.Domain.Intefaces;
using alcateiasolucoesemtecnologia.Repositories.Repository.Base;
using Microsoft.EntityFrameworkCore;

namespace alcateiasolucoesemtecnologia.Repositories.Repository
{
    public class ValidateEmailRepository : BaseRepository<Usuarios>, IValidatedEmailRepository
    {
        private readonly DataContexto _dataContexto;

        public ValidateEmailRepository(DataContexto dataContexto) : base(dataContexto)
        {
            _dataContexto = dataContexto;
        }

        public async Task Delete(Usuarios usuarios)
        {
            var user = await _dataContexto.Set<Usuarios>().AsNoTracking().FirstOrDefaultAsync(e => e.Email == usuarios.Email);
            user.isDeletado = true;
            if (user != null)
            {
                _dataContexto.Set<Usuarios>().Update(user);
            }

            await _dataContexto.SaveChangesAsync();
        }

        public async Task IsInvalidated(Usuarios usuarios)
        {
            var user = await _dataContexto.Set<Usuarios>().AsNoTracking().FirstOrDefaultAsync(e => e.Email == usuarios.Email);
            user.EmailConfirmed = false;
            if (user != null)
            {
                _dataContexto.Set<Usuarios>().Update(user);
            }

            await _dataContexto.SaveChangesAsync();
        }

        public async Task IsValidated(Usuarios usuarios)
        {
            var user = await _dataContexto.Set<Usuarios>().AsNoTracking().FirstOrDefaultAsync(e=>e.Email == usuarios.Email);
            user.EmailConfirmed = true;
            if (user != null) {
                _dataContexto.Set<Usuarios>().Update(user);
            }

           await _dataContexto.SaveChangesAsync();
        }
    }
}
