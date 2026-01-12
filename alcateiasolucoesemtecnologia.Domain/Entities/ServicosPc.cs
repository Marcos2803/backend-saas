namespace alcateiasolucoesemtecnologia.Domain.Entities
{
    public class ServicosPc
    {
        public int Id { get; set; }
        public string? NomeServico { get; set; }
        public string? Descricao { get; set; }
        public ICollection<FuncionarioServicos>? FuncionarioServicos { get; set; }

    }
}
