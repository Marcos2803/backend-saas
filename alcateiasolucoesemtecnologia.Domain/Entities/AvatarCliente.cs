namespace alcateiasolucoesemtecnologia.Domain.Entities
{
    public class AvatarCliente
    {
        public long Id { get; set; }
        public string? Email { get; set; }
        public string? NomeCompleto { get; set; }
        public byte[]? Avatar { get; set; }
    }
}
