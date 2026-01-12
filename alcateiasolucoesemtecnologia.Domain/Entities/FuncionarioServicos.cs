namespace alcateiasolucoesemtecnologia.Domain.Entities
{
    public class FuncionarioServicos
    {
        public int Id { get; set; }
        public decimal Preco { get; set; }
        public TimeSpan Duracao { get; set; }
        public int FuncionarioId { get; set; }
        public Funcionarios? Funcionarios { get; set; }
        public int ServicoId { get; set; }
        public ServicosPc? Servicos { get; set; }
    }
}
