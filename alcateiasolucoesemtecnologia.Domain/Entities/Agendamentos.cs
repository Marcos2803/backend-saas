namespace alcateiasolucoesemtecnologia.Domain.Entities
{
    public class Agendamentos
    {
        public long Id { get; set; }    
        public long ClienteBarbeariaId { get; set; }
        public ClientesBarbearia? ClientesBarbearia { get; set; }
        public long ClienteSistemaId { get; set; }  
        public ClientesSistema? ClientesSistema { get; set; }
        public DateTime DataAgendamento { get; set; }
        public DateTime Hora { get;set; }
        public int Dia { get; set; }
        public string? Semana { get; set; }
        public string? Mes { get;set; }
        public int Ano { get; set; }
        public int StatusId { get; set; }
        public StatusAgendamento? StatusAgendamento{ get; set; }
        public int TipoServicoId { get; set; }
        public TipoServicos? TipoServicos{ get; set; }
    }
}
