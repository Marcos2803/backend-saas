namespace alcateiasolucoesemtecnologia.Domain.Entities
{
    public class Cargos
    {
        public int Id { get; set; }
        public string? Cargo { get; set; }
        public string? Descricao { get; set; }
        public Funcionarios? Funcionarios { get; set; }
    }
}
