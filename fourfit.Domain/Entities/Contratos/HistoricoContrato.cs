using fourfit.Domain.Enumerables;

namespace fourfit.Domain.Entities.Contratos
{
    public class HistoricoContrato
    {
        public long Id { get; set; }
        public long ContratoAlunoId { get; set; }
        public ContratoAluno ContratoAluno { get; set; }
        public TipoEventoContratoEnum TipoEvento { get; set; }
        public string Descricao { get; set; }
        public string Origem { get; set; }
        public DateTime CriadoEm { get; set; }
        public string? UsuarioResponsavelId { get; set; }
    }
}
