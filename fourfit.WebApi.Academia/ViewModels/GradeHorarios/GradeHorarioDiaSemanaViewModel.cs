namespace fourfit.WebApi.Academia.ViewModels.GradeHorarios
{
    public class GradeHorarioDiaSemanaViewModel
    {
        public long Id { get; set; }
        public int DiaSemana { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFim { get; set; }
        public bool Ativo { get; set; }
    }
}
