using alcateiasolucoesemtecnologia.Domain.Services;

namespace alcateiasolucoesemtecnologia.Domain.Entities
{
    public class LogsErrorJson
    {
        public PcSettings? PcSettings { get; set; }
        public string? UserId { get; set; }
        public string? Metodo { get; set; }
        public string? Mensagem { get; set; }
    }
}
