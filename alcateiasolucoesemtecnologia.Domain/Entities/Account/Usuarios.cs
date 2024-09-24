using Microsoft.AspNetCore.Identity;

namespace alcateiasolucoesemtecnologia.Domain.Entities.Account
{
    public class Usuarios: IdentityUser
    {
        public string? PrimeiroNome { get; set; }
        public string? UltimoNome { get;set; }
        public int TipoConta { get; set; }
    }
}
