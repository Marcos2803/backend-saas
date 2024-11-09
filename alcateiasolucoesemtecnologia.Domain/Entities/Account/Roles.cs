using Microsoft.AspNetCore.Identity;

namespace alcateiasolucoesemtecnologia.Domain.Entities.Account
{
    public class Roles:IdentityRole
    {
        public string? Nome { get; set; }
        public List<Profiles>? Profiles { get; set; }
    }
}
