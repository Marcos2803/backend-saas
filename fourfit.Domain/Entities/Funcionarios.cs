
using fourfit.Domain.Entities.Account;

namespace fourfit.Domain.Entities
{
    public class Funcionarios
    {
        public int Id { get; set; }
        public DateTime DataCriacao { get; set; }
        public byte[]? Foto { get; set; }
        public string? NomeFuncionario { get; set; }
        public string? Rg { get; set; }
        public string? Cpf_Cnpj { get; set; }
        public DateTime DataNascimento { get; set; }
        public string? Celular { get; set; }
        public string? Email { get; set; }
        public bool? Ativo { get; set; }
        public string? Endereco { get; set; }
        public string? UserId { get; set; }
        public Usuarios? Usuarios { get; set; }
        public int CargoId { get; set; }
        public Cargos? Cargos { get; set; }
        public int EmpresaId { get; set; }
        public int EstabelecimentoId { get; set; }
        public Empresas? Empresas { get; set; }
        public Estabelecimentos? Estabelecimentos{get; set;}
        public ICollection<FuncionarioServicos>? FuncionarioServicos { get; set; }
        public ICollection<TurmaAula>? TurmasAula { get; set; }

        public void AtualizarDados(
            string? nomeFuncionario,
            string? rg,
            string? cpfCnpj,
            DateTime dataNascimento,
            string? celular,
            string? email,
            string? endereco,
            string? userId,
            int cargoId,
            int empresaId,
            int estabelecimentoId,
            bool? ativo = null)
        {
            NomeFuncionario = nomeFuncionario?.Trim();
            Rg = rg?.Trim();
            Cpf_Cnpj = cpfCnpj?.Trim();
            DataNascimento = dataNascimento;
            Celular = celular?.Trim();
            Email = email?.Trim();
            Endereco = endereco?.Trim();
            UserId = userId;
            CargoId = cargoId;
            EmpresaId = empresaId;
            EstabelecimentoId = estabelecimentoId;

            if (ativo.HasValue)
                Ativo = ativo.Value;
        }

        public void Desativar()
        {
            Ativo = false;
        }
    }
}
