namespace fourfit.WebApi.Academia.ViewModels.Planos
{
    public class PlanoAcademiaViewModel
    {
        public long Id { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public decimal ValorBase { get; set; }
        public int DuracaoMeses { get; set; }
        public int LimiteAulasSemana { get; set; }
        public bool AcessoLivre { get; set; }
        public bool Ativo { get; set; }
    }
}
