

using fourfit.Domain.Entities.Account;

namespace fourfit.Domain.Entities
{
    public class ClienteSistemaUsuarios
    {
        public long Id { get; set; }
        public string? UserId { get; set; }
        public Usuarios? Usuarios { get; set; }  

        public long IdClienteSistema { get;set; }
        public ClientesSistema? ClientesSistema { get; set; }
    }
}
