namespace fourfit.WebApi.Academia.ViewModels.GradeHorarios
{
    public class GradeHorarioItemViewModel
    {
        public long Id { get; set; }
        public int EstabelecimentoId { get; set; }
        public long ModalidadeId { get; set; }
        public int FuncionarioId { get; set; }
        public string? Titulo { get; set; }
        public string? Descricao { get; set; }
        public int DiaSemana { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFim { get; set; }
        public DateTime DataInicioVigencia { get; set; }
        public DateTime? DataFimVigencia { get; set; }
        public int CapacidadeMaxima { get; set; }
        public bool PermiteListaEspera { get; set; }
        public bool Ativa { get; set; }
    }
}
