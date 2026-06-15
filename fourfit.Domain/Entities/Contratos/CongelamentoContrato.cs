namespace fourfit.Domain.Entities.Contratos
{
    public class CongelamentoContrato
    {
        public long Id { get; set; }
        public long ContratoAlunoId { get; set; }
        public ContratoAluno ContratoAluno { get; set; }
        public DateTime DataInicioCongelamento { get; set; }
        public DateTime? DataFimCongelamento { get; set; }
        public string Motivo { get; set; }
        public string? Observacao { get; set; }
        public DateTime CriadoEm { get; set; }
        public DateTime? EncerradoEm { get; set; }

        public void Encerrar(DateTime? dataFimCongelamento = null, string? observacao = null)
        {
            DataFimCongelamento = dataFimCongelamento ?? DateTime.Now;
            Observacao = string.IsNullOrWhiteSpace(observacao) ? Observacao : observacao;
            EncerradoEm = DateTime.Now;
        }
    }
}
