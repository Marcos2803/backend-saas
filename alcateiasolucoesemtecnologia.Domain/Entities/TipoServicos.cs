namespace alcateiasolucoesemtecnologia.Domain.Entities
{
    public class TipoServicos
    {
        public int Id { get; set; }
        public string? TipoName { get; set; }
        public ICollection<Agendamentos>? Agendamentos { get; set; }
    }
}
