using System.ComponentModel.DataAnnotations;

namespace alcateiasolucoesemtecnologia.WebApi.Barbearia.ViewModels
{
    public class ChangePasswordViewModel
    {
        public string? Email { get; set; }

        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Senha antiga")]
        public string? OldPassword { get; set; }

        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Senha nova")]
        public string? NewPassword { get; set; }
    }
}

