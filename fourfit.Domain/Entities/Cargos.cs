namespace fourfit.Domain.Entities
{
    public class Cargos
    {
        public int Id { get; set; }
        public string? Cargo { get; set; }
        public string? Descricao { get; set; }
        public ICollection<Funcionarios>? Funcionarios { get; set; }

        public void AtualizarDados(string? cargo, string? descricao)
        {
            Cargo = cargo?.Trim();
            Descricao = descricao?.Trim();
        }
    }
}
