
using System.ComponentModel.DataAnnotations;

namespace alcateiasolucoesemtecnologia.WebApi.Barbearia.ViewModels
{
    public class ProfilesViewModel:GenericViewModel
    {
        
        public string? UserId { get; set; }
        public string? CaminhoAvatar { get; set; }
        public string? Avatar { get; set; }
        public string? RoleId { get; set; }
        
    }
}
