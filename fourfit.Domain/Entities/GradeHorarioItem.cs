namespace fourfit.Domain.Entities
{
    public class GradeHorarioItem
    {
        public long Id { get; set; }
        public int EstabelecimentoId { get; set; }
        public Estabelecimentos? Estabelecimento { get; set; }
        public long ModalidadeId { get; set; }
        public Modalidades? Modalidade { get; set; }
        public int FuncionarioId { get; set; }
        public Funcionarios? Funcionario { get; set; }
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

        public void AtualizarDados(
            int estabelecimentoId,
            long modalidadeId,
            int funcionarioId,
            string? titulo,
            string? descricao,
            int diaSemana,
            TimeSpan horaInicio,
            TimeSpan horaFim,
            DateTime dataInicioVigencia,
            DateTime? dataFimVigencia,
            int capacidadeMaxima,
            bool permiteListaEspera,
            bool ativa)
        {
            EstabelecimentoId = estabelecimentoId;
            ModalidadeId = modalidadeId;
            FuncionarioId = funcionarioId;
            Titulo = titulo?.Trim();
            Descricao = descricao?.Trim();
            DiaSemana = diaSemana;
            HoraInicio = horaInicio;
            HoraFim = horaFim;
            DataInicioVigencia = dataInicioVigencia.Date;
            DataFimVigencia = dataFimVigencia?.Date;
            CapacidadeMaxima = capacidadeMaxima;
            PermiteListaEspera = permiteListaEspera;
            Ativa = ativa;
        }
    }
}
