namespace fourfit.WebApi.Academia.ViewModels.TurmasAula
{
    public class TurmaAulaViewModel
    {
        public long Id { get; set; }
        public int EstabelecimentoId { get; set; }
        public long ModalidadeId { get; set; }
        public int FuncionarioId { get; set; }
        public string? Titulo { get; set; }
        public string? Descricao { get; set; }
        public DateTime DataAula { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFim { get; set; }
        public int CapacidadeMaxima { get; set; }
        public bool PermiteListaEspera { get; set; }
        public bool Ativa { get; set; }
    }
}
