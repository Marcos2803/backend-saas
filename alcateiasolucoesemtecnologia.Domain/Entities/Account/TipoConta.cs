namespace alcateiasolucoesemtecnologia.Domain.Entities.Account
{
    public class TipoConta
    {
        public int Id { get; set; } 
        public string? Tipo { get; set; }
        public string? Descricao { get; set; }
        public ICollection<Usuarios>? Usuarios { get; set; }
        public ICollection<ClienteSistemaFinanceiro>? ClienteSistemaFinanceiros { get; set; }
    }
}
