

using fourfit.Domain.Entities.Generics;

namespace fourfit.Domain.Entities
{
    public class ClientesSistema:EntityGenerics
    {
        public long Id { get; set; }
        public string? NomeProprietario { get; set; }
        public string? Email { get; set; }
        public string? Site { get; set; }
        public string? NomeFantasia { get; set; }
        public DateTime DataCadastro { get; set; }
        public string? Cnpj { get; set; }
        public string? CnpjMask { get; set; }
        public string? Contato { get; set; }
        public long? QuantidadeFuncionarios { get; set; }
        public bool Ativo{get;set;}

        public ICollection<ClientesAcademia>? ClientesAcademia { get; set; }
        public ICollection<Agendamentos>? Agendamentos { get; set; }
        public ICollection<ClienteSistemaUsuarios>? ClienteSistemaUsuarios { get; set; }
        public ICollection<ClienteSistemaFinanceiro>? ClienteSistemaFinanceiros { get; set; }
    }
}
