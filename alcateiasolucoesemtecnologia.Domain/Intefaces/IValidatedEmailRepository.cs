using alcateiasolucoesemtecnologia.Domain.Entities.Account;
using alcateiasolucoesemtecnologia.Domain.Intefaces.Base;

namespace alcateiasolucoesemtecnologia.Domain.Intefaces
{
    public interface IValidatedEmailRepository:IBaseRepository<Usuarios>
    {
        Task IsValidated(Usuarios usuarios);
        Task IsInvalidated(Usuarios usuarios);
        Task Delete(Usuarios usuarios);
    }
}
