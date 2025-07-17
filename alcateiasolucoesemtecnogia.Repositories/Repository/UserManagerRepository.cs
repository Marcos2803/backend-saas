using alcateiasolucoesemtecnoliga.Infra.Data.Contexto;
using alcateiasolucoesemtecnologia.Domain.Entities.Account;
using alcateiasolucoesemtecnologia.Domain.Intefaces;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Data;


namespace alcateiasolucoesemtecnologia.Repositories.Repository
{
    public class UserManagerRepository : IUserManagerRepository
    {
        
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<Usuarios> _userManager;
        private readonly DataContexto _dataContexto;

        public UserManagerRepository(RoleManager<IdentityRole> roleManager, UserManager<Usuarios> userManager)
        {
            
           _roleManager = roleManager;
            _userManager = userManager;
        }
        public async Task<string> AddNewRoles(Roles roles)
        {
            bool roleExists = await _roleManager.RoleExistsAsync(roles.Name);
            
            if (!roleExists)
            {
               var result = await _roleManager.CreateAsync(roles);
                if (result.Succeeded)
                {
                    return $"O papel de perfil {roles.Name}, foi criado com sucesso.";
                }
                else
                {
                    var erros = string.Join(", ", result.Errors.Select(e=>e.Description));
                    return $"Erro ao criar o papel de perfil '{roles.Name}': {erros}";
                }

            }
            else
            {
                return $"O papel de perfil '{roles.Name}' já existe.";
            }
            
            
            
        }

        public async Task<IEnumerable<RolesUsers>> BuscarRolesPorUserId(string userId)
        {
             var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return new List<RolesUsers>();

            var roles = await _userManager.GetRolesAsync(user);
            return roles.Select(r => new RolesUsers
            {
                RoleId = r,
                UserId = userId
            });
        }

        public async Task<string> DeleteRoles(Roles roles)
        {
            try
            {
                var findUser = await _roleManager.FindByIdAsync(roles.Id);
                
                //bool roleExists = await _roleManager.RoleExistsAsync(findUser.Name);
                if (findUser!=null) {

                    var result = await _roleManager.DeleteAsync(findUser);
                    if (result.Succeeded)
                    {
                        return $"O papel de perfil {roles.Name}, excluido com sucesso.";
                    }
                    else
                    {
                        var erros = string.Join(", ", result.Errors.Select(e => e.Description));
                        return $"Erro ao excluir o papel de perfil '{roles.Name}': {erros}";
                    }

                }
                else
                {
                    return $"O papel de perfil '{roles.Name}' já existe.";
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        public async Task DeleteUser(Usuarios usuarios)
        {
            try
            {
                var user = await _dataContexto.Set<Usuarios>()
                    .AsNoTracking()
                    .FirstOrDefaultAsync(e => e.Email == usuarios.Email);

                if (user != null)
                {
                    user.isDeletado = true; // Altere aqui
                    _dataContexto.Set<Usuarios>().Update(user);
                    await _dataContexto.SaveChangesAsync();
                }
                else
                {
                   
                    throw new Exception($"Usuário com email {usuarios.Email} não encontrado.");
                }
            }
            catch (Exception ex)
            {
               
                Console.WriteLine($"Erro ao deletar usuário: {ex.Message}");
                throw;
            }
        }

        public async Task<IEnumerable<IdentityRole>> GetAllRoles()
        {
            try
            {
                var result = await _roleManager.Roles.ToListAsync();
                if (result.Count > 0)
                {
                    return (IEnumerable<IdentityRole>)result;
                }
                return null;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public async Task<IEnumerable<IdentityRole>> GetByUserId(string userId)
        {
            var result = await _roleManager.Roles.Where(x=>x.Id == userId).ToListAsync();
            if (result.Count > 0)
            {
                return (IEnumerable<IdentityRole>)result;
            }
            return null;
        }

        public async Task<string> RegisterRolesToUser(string UserId, string RoleId)
        {
            var user = await _userManager.FindByIdAsync(UserId);
            if (user == null)
                return "Usuario não encontrado";

            var role = await _roleManager.Roles.FirstOrDefaultAsync(r => r.Id == RoleId);
            if (role == null)
                return "Role não encontrada.";

            if (await _userManager.IsInRoleAsync(user, role.Name))
                return "Usuário já possui essa role.";

            var result = await _userManager.AddToRoleAsync(user, role.Name);
                       
            if (result.Succeeded)
                return "Role atribuída ao usuário com sucesso.";
            else
                return "Erro ao atribuir a role: " + string.Join(", ", result.Errors.Select(e => e.Description));
        }
    }
}
