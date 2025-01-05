using Microsoft.AspNetCore.Identity;

namespace alcateiasolucoesemtecnologia.Domain.Entities.Account
{
    public class Roles : IdentityRole
    {
        public ICollection<Profiles>? Profiles { get; set; }
    }
}
