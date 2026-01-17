namespace alcateiasolucoesemtecnologia.Domain.Entities
{
    public class Estabelecimentos
    {
        public int EstabelecimentoId { get; set; }
        public string? NomeFantasia { get; set; }
        public string? RazaoSocial { get; set; }
        public string? CNPJ { get; set; }
        public string? Telefone { get; set; }
        public string? Email { get; set; }
        public DateTime? DataCriacao { get; set; } = DateTime.Now;
        public DateTime? DataAt { get; set; }
        public bool Ativo { get; set; }
        public int EmpresaId { get; set; }
        public Empresas? Empresas { get; set; }
        public int EnderecoEstabelecimentosId{ get; set; }
        public EnderecoEstabelecimentos? EnderecoEstabelecimentos { get; set; }
        public ICollection<UsuarioEstabelecimento>? UsuarioEstabelecimentos { get; set; }
        public ICollection<Funcionarios>? Funcionarios { get; set; }
        public ICollection<ServicosEstalecimentos>? ServicosEstalecimentos { get; set; }

    }
}
