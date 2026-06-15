
using fourfit.Domain.Entities.Account;
using fourfit.Domain.Intefaces.Base;


namespace fourfit.Domain.Intefaces
{
    public interface IValidatedEmailRepository:IBaseRepository<Usuarios>
    {
        Task IsValidated(Usuarios usuarios);
        Task IsInvalidated(Usuarios usuarios);
        Task Delete(Usuarios usuarios);
    }
}
