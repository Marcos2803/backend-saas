using alcateiasolucoesemtecnologia.Domain.Entities.Account;

namespace alcateiasolucoesemtecnologia.Domain.Entities
{
    public class Empresas
    {
        public int EmpresaId { get; set; }
        public string? RazaoSocial { get;set; }
        public string? ProprietarioNome { get; set; }
        public string? CNPJ { get; set; }
        public string? Telefone { get; set; }
        public string? Email { get; set; }
        public DateTime? DataCriacao { get; set; } = DateTime.Now;
        public DateTime? DataAt { get; set; }
        public bool? Ativo { get; set; }
        public string? UserId { get; set; }
        public Usuarios? Usuarios { get; set; }
        public byte[]? Logo { get; set; }
        public ICollection<Estabelecimentos>? Estabelecimentos { get; set; }
        public ICollection<Funcionarios>? Funcionarios { get; set; }
    }
}
