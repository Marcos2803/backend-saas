

using alcateiasolucoesemtecnologia.Domain.Entities.Account;

namespace alcateiasolucoesemtecnologia.Domain.Entities
{
    public class ClientesEnderecos
    {
        public long Id { get; set; }
        public string? Endereco { get; set; }
        public int Numero { get; set; }
        public string? Bairro { get; set; }
        public string? Cidade { get; set; }
        public string? Estado { get; set; }
        public ICollection<Profiles>? Profiles { get; set; }
    }
}
