using System.Security.Claims;
using fourfit.Domain.Entities.Account;
using fourfit.Domain.Intefaces;
using Microsoft.AspNetCore.Identity;

namespace fourfit.Repositories.Repository
{
    public class UsuariosRepository : IUsuariosRepository
    {
        private readonly UserManager<Usuarios> _userManager;
        private readonly SignInManager<Usuarios> _signInManager;
        
        public UsuariosRepository(UserManager<Usuarios> userManager, 
            SignInManager<Usuarios> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            
        }
        public async Task<IdentityResult> AddToRoleAsync(Usuarios user, string role)
        {
           return await _userManager.AddToRoleAsync(user, role);
        }

        public async Task<IdentityResult> ChangePasswordAsync(Usuarios users, string oldPassword, string newPassword)
        {
            return await _userManager.ChangePasswordAsync(users, oldPassword, newPassword);
        }

        public async Task<bool> CheckPasswordAsync(Usuarios user, string password)
        {
            return await _userManager.CheckPasswordAsync(user, password);
        }

        public async Task<IdentityResult> ConfirmEmailAsync(Usuarios user, string token)
        {
            return await _userManager.ConfirmEmailAsync(user, token);
        }

        public async Task<IdentityResult> CreateUserAsync(Usuarios user, string password)
        {
            return await _userManager.CreateAsync(user, password);
        }

        public async Task<IdentityResult> CreateUserAsync(Usuarios user)
        {
            return await _userManager.CreateAsync(user);
        }
               

        public async Task<IdentityResult> DeleteUserAsync(Usuarios user)
        {
            return await _userManager.DeleteAsync(user);
        }

        public async Task<Usuarios> FindUserByEmailAsync(string email)
        {
            return await _userManager.FindByNameAsync(email);
        }

        public async Task<Usuarios> FindUserById(string userId)
        {
            return await _userManager.FindByIdAsync(userId); 
        }

        public async Task<Usuarios> FindUserByNameAsync(string userName)
        {
            return await _userManager.FindByNameAsync(userName);
        }

        public async Task<string> ForgotPassword(Usuarios user)
        {
            return await _userManager.GeneratePasswordResetTokenAsync(user);
        }

        public async Task<string> GenerateEmailConfirmationTokenAsync(Usuarios user)
        {
            return await _userManager.GenerateEmailConfirmationTokenAsync(user);
        }

        public async Task<IList<Claim>> GetClaimsAsync(Usuarios user)
        {
            
            return await _userManager.GetClaimsAsync(user);
        }

        public async Task<IList<string>> GetRoles(Usuarios user)
        {
            var result = await _userManager.GetRolesAsync(user);
            if (result.Any())
            {
                return result;
            }
            return new List<string>();
            
        }

        public async Task<bool> IsEmailConfirmedAsync(Usuarios user)
        {
            return await _userManager.IsEmailConfirmedAsync(user);
        }

        public async Task<IdentityResult> RemoveFromRoleAsync(Usuarios user, string role)
        {
            return await _userManager.RemoveFromRoleAsync(user, role);
        }

        public Task<IdentityResult> RemoveUserAsync(Usuarios user)
        {
            throw new NotImplementedException();
        }

        public async Task<IdentityResult> ResetPasswordAsync(Usuarios users, string token, string password)
        {
            return await _userManager.ResetPasswordAsync(users, token, password);
        }

        public async Task<SignInResult> SignInManager(Usuarios user, string password)
        {
            return await _signInManager.PasswordSignInAsync(user.UserName, password, isPersistent: false, lockoutOnFailure: false);
        }

        public async Task<IdentityResult> UpdateUserAsync(Usuarios user)
        {
            return await _userManager.UpdateAsync(user);
        }

       
    }
}
