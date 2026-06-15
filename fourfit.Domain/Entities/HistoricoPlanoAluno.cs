namespace fourfit.Domain.Entities
{
    public class HistoricoPlanoAluno
    {
        public long Id { get; set; }
        public long PlanoAlunoId { get; set; }
        public PlanoAluno PlanoAluno { get; set; }
        public string Acao { get; set; }
        public DateTime Data { get; set; }
        public string Observacao { get; set; }
    }
}
