namespace alcateiasolucoesemtecnologia.Domain.Entities
{
    public class EnderecoEstabelecimentos
    {
        public int Id { get; set; }
        public string? Cep { get; set; }
        public string? Rua { get; set; }
        public int Numero { get; set; }
        public string? Bairro { get; set; }
        public string? Cidade { get; set; }
        public string? Estado {  get; set; }
        public ICollection<Estabelecimentos>? Estabelecimentos { get; set; }
    }
}
