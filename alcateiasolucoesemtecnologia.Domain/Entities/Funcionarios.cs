using alcateiasolucoesemtecnologia.Domain.Entities.Account;

namespace alcateiasolucoesemtecnologia.Domain.Entities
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
        public string? Endereço { get; set; }
        public string? UserId { get; set; }
        public Usuarios? Usuarios { get; set; }
        public int CargoId { get; set; }
        public Cargos? Cargos { get; set; }
        public int EmpresaId { get; set; }
        public int EstabelecimentoId { get; set; }
        public Empresas? Empresas { get; set; }
        public Estabelecimentos? Estabelecimentos{get; set;}
        public ICollection<FuncionarioServicos>? FuncionarioServicos { get; set; }

    }
}
