
using System.ComponentModel.DataAnnotations;
using fourfit.Domain.MessagesErros;

namespace fourfit.WebApi.Academia.ViewModels
{
    public class UsuariosSignInViewModel
    {
        [Display(Name ="Usuário")]
        [Required(ErrorMessage = ErrorMessages.RequiredField)]
        [EmailAddress(ErrorMessage = ErrorMessages.InvalidEmail)]
        public string? UserName { get; set; }
        [Display(Name = "Senha")]
        [Required(ErrorMessage = ErrorMessages.RequiredField)]
        [StringLength(255, ErrorMessage = ErrorMessages.InvalidPassword, MinimumLength = 6)]
        public string?Password { get; set; }
        public bool RememberMe { get; set; }
    }
}
