

using fourfit.Domain.Entities.Account;

namespace fourfit.Domain.Entities
{
    public class Generos
    {
        public int? Id { get; set; }
        public string? Name { get; set; }
        public ICollection<Usuarios>? Usuarios { get; set; }
        public ICollection<Profiles>? Profiles { get; set; }
    }
}
