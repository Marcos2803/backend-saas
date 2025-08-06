using System.ComponentModel.DataAnnotations.Schema;

namespace alcateiasolucoesemtecnologia.Domain.Entities
{
    //[NotMapped]
    public class ClientesSistemasResultados
    {
        public long Id { get; set; }
        public string? NomeFantasia { get; set; }
        public long DiaPagamento { get; set; }  
        public string? ValorString { get; set; }
        public decimal? Valores { get; set; }
        public string? Tipo { get; set; }
        public bool? Ativo { get; set; }
    }
}
