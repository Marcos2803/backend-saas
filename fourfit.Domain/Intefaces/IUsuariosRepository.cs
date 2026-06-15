using fourfit.Domain.Entities.Account;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace fourfit.Domain.Intefaces
{
    public interface IUsuariosRepository
    {
        Task<IdentityResult> CreateUserAsync(Usuarios user, string password);
        Task<IdentityResult> CreateUserAsync(Usuarios user);
        Task<Usuarios> FindUserById(string userId);
        Task<Usuarios> FindUserByNameAsync(string userName);
        Task<Usuarios> FindUserByEmailAsync(string email);
        Task<IdentityResult> UpdateUserAsync(Usuarios user);
        Task<string> ForgotPassword(Usuarios user);
        Task<bool> IsEmailConfirmedAsync(Usuarios user);
        Task<IdentityResult> DeleteUserAsync(Usuarios user);
        Task<IdentityResult> ResetPasswordAsync(Usuarios users, string token, string password);
        Task<IdentityResult> ChangePasswordAsync(Usuarios users, string oldPassword, string newPassword);
        Task<bool> CheckPasswordAsync(Usuarios user, string password);
        Task<IList<string>> GetRoles(Usuarios user);
        Task<IList<Claim>> GetClaimsAsync(Usuarios user);
        Task<IdentityResult> AddToRoleAsync(Usuarios user, string role);
        Task<IdentityResult> RemoveFromRoleAsync(Usuarios user, string role);
        Task<IdentityResult> RemoveUserAsync(Usuarios user);
        Task<IdentityResult> ConfirmEmailAsync(Usuarios user, string token);
        Task<string> GenerateEmailConfirmationTokenAsync(Usuarios user);
        Task<SignInResult> SignInManager(Usuarios user, string password);
       
       
    }
}
