using Microsoft.AspNetCore.Identity;

namespace fourfit.Domain.Entities.Account
{
    public class Roles : IdentityRole
    {
        public ICollection<Profiles>? Profiles { get; set; }
    }
}
