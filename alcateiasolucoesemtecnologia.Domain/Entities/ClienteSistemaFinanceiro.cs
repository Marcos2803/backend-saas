using alcateiasolucoesemtecnologia.Domain.Entities.Account;

namespace alcateiasolucoesemtecnologia.Domain.Entities
{
    public class ClienteSistemaFinanceiro
    {
        public int Id { get; set; }
        public decimal Valores { get; set; }
        public bool Status { get; set; }
        public int IdTipoConta { get; set; }
        public TipoConta? TipoConta { get; set; }
        public long DiaPagamento { get; set; }
        public long IdClienteSistema { get; set; }
        public ClientesSistema? ClientesSistema { get; set; }
    }
}
