using alcateiasolucoesemtecnologia.Domain.Entities.Account;
using Microsoft.AspNetCore.Identity;

namespace alcateiasolucoesemtecnologia.Domain.Intefaces
{
    public interface IUserManagerRepository
    {
        Task<string> AddNewRoles(Roles roles);
        Task<string> DeleteRoles(Roles roles);
        Task<IEnumerable<IdentityRole>> GetAllRoles();
        Task<IEnumerable<IdentityRole>> GetByUserId(string userId); 
        Task<IEnumerable<RolesUsers>> GetByUserRolesById(string userId);
    }
}
