using alcateiasolucoesemtecnologia.Domain.Entities.Generics;

namespace alcateiasolucoesemtecnologia.Domain.Entities
{
    public class ClientesBarbearia: EntityGenerics
    {
        public long Id { get; set; }    
        public string? NomeCliente { get; set; }
        public DateTime DataCadastro { get; set; }

        public long ClientesSistemaId { get; set; } 
        public ClientesSistema? ClientesSistema { get; set; }

        public ICollection<Agendamentos>? Agendamentos { get; set; }

    }
}
