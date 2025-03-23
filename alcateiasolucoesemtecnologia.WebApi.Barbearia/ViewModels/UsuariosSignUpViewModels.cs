using System.ComponentModel.DataAnnotations;

namespace alcateiasolucoesemtecnologia.WebApi.Barbearia.ViewModels
{
    public class UsuariosSignUpViewModels
    {
        [Display(Name ="Primeiro Nome")]
        [Required(ErrorMessage ="Campo obrigatório")]
        public string? PrimeiroNome { get; set; }
        [Display(Name = "Último Nome")]
        [Required(ErrorMessage = "Campo obrigatório")]
        public string? UltimoNome { get; set; }
        [Display(Name = "E-mail")]
        [Required(ErrorMessage = "Campo obrigatório")]
        [EmailAddress(ErrorMessage ="E-mail obrigatório")]
        public string? Email { get; set; }
        [Display(Name = "Genero")]
        [Required(ErrorMessage = "Campo obrigatório")]
        public int GenerosId { get; set; }   

        [Display(Name = "Senha")]
        [Required(ErrorMessage = "Campo obrigatório")]
        public string? Senha { get; set; }

        [Display(Name = "Confirme a senha")]
        [Required(ErrorMessage = "Campo obrigatório")]
        [Compare("Senha")]
        public string? ConfirmeSenha { get; set; }
        
       
    }
}
