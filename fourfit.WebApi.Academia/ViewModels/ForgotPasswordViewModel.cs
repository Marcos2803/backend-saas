using System.ComponentModel.DataAnnotations;

namespace fourfit.WebApi.Academia.ViewModels
{
    public class ForgotPasswordViewModel
    {
        [Required(ErrorMessage = "E-mail obrigatório")]
        [EmailAddress(ErrorMessage ="E-mail inválido")]
        public string? Email { get; set; }
    }
}
