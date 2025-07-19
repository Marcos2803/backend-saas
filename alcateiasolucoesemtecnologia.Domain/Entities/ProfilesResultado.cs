namespace alcateiasolucoesemtecnologia.Domain.Entities
{
    public class ProfilesResultado
    {
       
        public int Id { get; set; }
        public string? UserId { get; set; }
        public string? Nome { get; set; }
        public string? UltimoNome {  get; set; }
        public string? Email { get; set; }
        public string? CaminhoAvatar { get; set; }
        public byte[]? Avatar { get; set; }
        public string? RoleId { get; set; }
        public List<string>? Roles { get; set; }
        public long EnderecoId{get;set;}
        public string? Endereco { get; set; }
        public int Numero { get; set; }
        public string? Bairro { get; set; }
        public string? Cidade { get; set; }
        public string? Estado { get; set; }
        public int GeneroId{get; set; }
        public string? Genero { get; set; }
    }
}
