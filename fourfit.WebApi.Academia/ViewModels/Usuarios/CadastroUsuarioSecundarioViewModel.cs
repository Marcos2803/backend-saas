using System.ComponentModel.DataAnnotations;

namespace fourfit.WebApi.Academia.ViewModels.Usuarios
{
    public class CadastroUsuarioSecundarioViewModel
    {
        [Required]
        public string? PrimeiroNome { get; set; }

        [Required]
        public string? UltimoNome { get; set; }

        [Required]
        [EmailAddress]
        public string? Email { get; set; }

        public int? GenerosId { get; set; }

        [Required]
        public string? Senha { get; set; }

        [Required]
        public string? ConfirmeSenha { get; set; }

        [Required]
        public int EmpresaId { get; set; }

        [Required]
        public int EstabelecimentoId { get; set; }
    }
}
