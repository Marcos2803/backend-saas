namespace alcateiasolucoesemtecnologia.Domain.Entities.Account
{
    public class Profiles
    {
        
        public int Id { get; set; }
        public DateTime DataCriacao { get; set; }
        public string? UserId { get; set; }
        public Usuarios? Usuarios { get; set; }
        public string? CaminhoAvatar { get; set; }
        public long? BlobId { get; set; }
        public ClientesBlobs? ClientesBlobs { get; set; }
        public string? RoleId { get; set; }
        public Roles? Roles { get; set; }
        public long? EnderecoId { get; set; }
        public ClientesEnderecos? ClientesEnderecos { get; set; }
        public int? GenerosId { get; set; }
        public Generos? Generos { get; set; }

    }
}
