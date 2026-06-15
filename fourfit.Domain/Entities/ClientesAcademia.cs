using fourfit.Domain.Entities.Account;
using fourfit.Domain.Entities.Generics;

namespace fourfit.Domain.Entities
{
    public class ClientesAcademia : EntityGenerics
    {
        public long Id { get; set; }
        public string? NomeCliente { get; set; }
        public DateTime DataCadastro { get; set; }
        public string? Contato { get; set; }
        public string? Email { get; set; }
        public string? UserId { get; set; }
        public Usuarios? Usuarios { get; set; }
        public int EmpresaId { get; set; }
        public Empresas? Empresa { get; set; }
        public int EstabelecimentoId { get; set; }
        public Estabelecimentos? Estabelecimento { get; set; }
        public long ClientesSistemaId { get; set; }
        public ClientesSistema? ClientesSistema { get; set; }
        public ICollection<Agendamentos>? Agendamentos { get; set; }
        public ICollection<PlanoAluno>? PlanosAluno { get; set; }
        public ICollection<ReservaAula>? ReservasAula { get; set; }
        public ICollection<Checkin>? Checkins { get; set; }

        public void AtualizarDados(
            string? nomeCliente,
            string? contato,
            string? email,
            string? userId,
            int empresaId,
            int estabelecimentoId,
            long clientesSistemaId,
            string? endereco,
            int numero,
            string? bairro,
            string? cidade,
            string? estado,
            string? cep)
        {
            NomeCliente = nomeCliente?.Trim();
            Contato = contato?.Trim();
            Email = email?.Trim();
            UserId = string.IsNullOrWhiteSpace(userId) ? null : userId.Trim();
            EmpresaId = empresaId;
            EstabelecimentoId = estabelecimentoId;
            ClientesSistemaId = clientesSistemaId;
            Endereco = endereco?.Trim();
            Numero = numero;
            Bairro = bairro?.Trim();
            Cidade = cidade?.Trim();
            Estado = estado?.Trim();
            CEP = cep?.Trim();
        }
    }
}
