

namespace fourfit.Domain.Entities.Generics
{
    public class PlanosAcademia
    {
        public long Id { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public decimal ValorBase { get; set; }
        public int DuracaoMeses { get; set; }
        public int LimiteAulasSemana { get; set; }
        public bool AcessoLivre { get; set; }
        public bool Ativo { get; set; }
        public ICollection<PlanoAluno>? PlanosAluno { get; set; }

        public void AtualizarDados(
            string nome,
            string descricao,
            decimal valorBase,
            int duracaoMeses,
            int limiteAulasSemana,
            bool acessoLivre,
            bool ativo)
        {
            Nome = nome.Trim();
            Descricao = descricao.Trim();
            ValorBase = valorBase;
            DuracaoMeses = duracaoMeses;
            LimiteAulasSemana = limiteAulasSemana;
            AcessoLivre = acessoLivre;
            Ativo = ativo;
        }
    }
}
