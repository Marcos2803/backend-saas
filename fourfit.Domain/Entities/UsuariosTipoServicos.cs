

using fourfit.Domain.Entities.Account;

namespace fourfit.Domain.Entities
{
    public class UsuariosTipoServicos: TipoConta
    {
        public DateTime DataCadastro { get; set; }
        public string? PrimeiroNome { get; set; }
        public string? UltimoNome { get; set; }
        public string? Email { get; set; }
        public string? UserName { get; set; }   
       
    }
}
