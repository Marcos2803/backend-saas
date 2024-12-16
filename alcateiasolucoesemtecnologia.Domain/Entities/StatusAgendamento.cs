namespace alcateiasolucoesemtecnologia.Domain.Entities
{
    public class StatusAgendamento
    {
        public int Id { get; set; }
        public string? StatusName { get; set; }  
        public ICollection<Agendamentos>? Agendamentos { get; set; }
    }
}
