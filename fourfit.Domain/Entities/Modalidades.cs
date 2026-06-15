

namespace fourfit.Domain.Entities
{
    public class Modalidades
    {
        public long Id { get; set; }
        public string? Descricao { get; set; }
        public bool PermiteCheckin { get; set; }
        public string? Status { get; set; }
        public ICollection<TurmaAula>? TurmasAula { get; set; }

        public void AtualizarDados(
            string? descricao,
            bool permiteCheckin,
            string? status)
        {
            Descricao = descricao?.Trim();
            PermiteCheckin = permiteCheckin;
            Status = status?.Trim();
        }
    }
}
