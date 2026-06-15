using System.ComponentModel.DataAnnotations;

namespace fourfit.WebApi.Academia.ViewModels
{
    public class GenericViewModel
    {
        [Display(Name ="Endereço")]
        public string? Endereco { get; set; }
        [Display(Name = "Número")]
        public int Numero { get; set; }
        [Display(Name = "Bairro")]
        public string? Bairro { get; set; }
        [Display(Name = "Cidade")]
        public string? Cidade { get; set; }
        [Display(Name = "UF")]
        public string? Estado { get; set; }
    }
}
