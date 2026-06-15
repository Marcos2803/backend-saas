namespace fourfit.Domain.Entities
{
    public class GradeHorarioDiaSemana
    {
        public long Id { get; set; }
        public long GradeHorarioId { get; set; }
        public GradeHorario? GradeHorario { get; set; }
        public int DiaSemana { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFim { get; set; }
        public bool Ativo { get; set; }

        public void AtualizarDados(
            int diaSemana,
            TimeSpan horaInicio,
            TimeSpan horaFim,
            bool ativo)
        {
            DiaSemana = diaSemana;
            HoraInicio = horaInicio;
            HoraFim = horaFim;
            Ativo = ativo;
        }
    }
}
