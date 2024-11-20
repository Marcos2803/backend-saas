using alcateiasolucoesemtecnologia.Domain.MessagesErros;
using System.ComponentModel.DataAnnotations;

namespace alcateiasolucoesemtecnologia.WebApi.Barbearia.ViewModels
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
