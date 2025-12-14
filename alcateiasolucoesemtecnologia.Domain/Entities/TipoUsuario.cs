using alcateiasolucoesemtecnologia.Domain.Entities.Account;

namespace alcateiasolucoesemtecnologia.Domain.Entities
{
    public class TipoUsuario
    {
        public int Id { get; set; }
        public string? UserId { get; set; }
        public Usuarios? Usuarios { get; set; }
        public int IdTipoUsuarioContrato { get; set; }
        public TipoUsuarioContrato? TipoUsuarioContrato { get; set; }
    }

    public class TipoUsuarioContrato
    {
        public int Id { get; set; }
        public string? TipoContrato { get; set; }
        public ICollection<TipoUsuario>? TipoUsuarios { get; set; }
    }
}
