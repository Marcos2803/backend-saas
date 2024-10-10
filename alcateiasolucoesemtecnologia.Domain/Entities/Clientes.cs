using alcateiasolucoesemtecnologia.Domain.Entities.Generics;

namespace alcateiasolucoesemtecnologia.Domain.Entities
{
    public class Clientes:EntityGenerics
    {
        public string? Id { get; set; }
        public string? NomeFantasia { get; set; }
        public DateTime DataCadastro { get; set; }
    }
}
