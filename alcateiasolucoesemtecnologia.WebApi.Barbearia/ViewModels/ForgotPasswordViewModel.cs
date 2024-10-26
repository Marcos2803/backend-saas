using System.ComponentModel.DataAnnotations;

namespace alcateiasolucoesemtecnologia.WebApi.Barbearia.ViewModels
{
    public class ForgotPasswordViewModel
    {
        [Required(ErrorMessage = "E-mail obrigatório")]
        [EmailAddress(ErrorMessage ="E-mail inválido")]
        public string? Email { get; set; }
    }
}
