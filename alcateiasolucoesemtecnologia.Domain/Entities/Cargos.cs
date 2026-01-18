namespace alcateiasolucoesemtecnologia.Domain.Entities
{
    public class Cargos
    {
        public int Id { get; set; }
        public string? Cargo { get; set; }
        public string? Descricao { get; set; }

        // Relação 1 cargo -> muitos funcionários
        public ICollection<Funcionarios>? Funcionarios { get; set; }
    }

}
