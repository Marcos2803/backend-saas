using alcateiasolucoesemtecnologia.Domain.Entities.Generics;

namespace alcateiasolucoesemtecnologia.Domain.Entities.Account
{
    public class Profiles:EntityGenerics
    {
        public int Id { get; set; }
        public string? UserId { get; set; }
        public Usuarios? Usuarios { get; set; }
        public string? CaminhoAvatar { get; set; }   
        public byte[]? Avatar { get; set; }
        public List<string>? Roles { get; set; }
       

    }
}
