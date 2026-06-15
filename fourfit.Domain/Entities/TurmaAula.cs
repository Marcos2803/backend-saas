namespace fourfit.Domain.Entities
{
    public class TurmaAula
    {
        public long Id { get; set; }
        public long? GradeHorarioId { get; set; }
        public GradeHorario? GradeHorario { get; set; }
        public int EstabelecimentoId { get; set; }
        public Estabelecimentos? Estabelecimento { get; set; }
        public long ModalidadeId { get; set; }
        public Modalidades? Modalidade { get; set; }
        public int FuncionarioId { get; set; }
        public Funcionarios? Funcionario { get; set; }
        public string? Titulo { get; set; }
        public string? Descricao { get; set; }
        public DateTime DataAula { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFim { get; set; }
        public int CapacidadeMaxima { get; set; }
        public bool PermiteListaEspera { get; set; }
        public bool Ativa { get; set; }
        public ICollection<ReservaAula>? ReservasAula { get; set; }
        public ICollection<Checkin>? Checkins { get; set; }

        public void AtualizarDados(
            int estabelecimentoId,
            long modalidadeId,
            int funcionarioId,
            string? titulo,
            string? descricao,
            DateTime dataAula,
            TimeSpan horaInicio,
            TimeSpan horaFim,
            int capacidadeMaxima,
            bool permiteListaEspera,
            bool ativa,
            long? gradeHorarioId = null)
        {
            GradeHorarioId = gradeHorarioId;
            EstabelecimentoId = estabelecimentoId;
            ModalidadeId = modalidadeId;
            FuncionarioId = funcionarioId;
            Titulo = titulo?.Trim();
            Descricao = descricao?.Trim();
            DataAula = dataAula.Date;
            HoraInicio = horaInicio;
            HoraFim = horaFim;
            CapacidadeMaxima = capacidadeMaxima;
            PermiteListaEspera = permiteListaEspera;
            Ativa = ativa;
        }
    }
}
