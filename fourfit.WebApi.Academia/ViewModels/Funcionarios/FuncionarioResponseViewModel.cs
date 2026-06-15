namespace fourfit.WebApi.Academia.ViewModels.Funcionarios
{
    public class FuncionarioResponseViewModel
    {
        public int Id { get; set; }
        public string? NomeFuncionario { get; set; }
        public string? Rg { get; set; }
        public string? Cpf_Cnpj { get; set; }
        public DateTime DataNascimento { get; set; }
        public string? Celular { get; set; }
        public string? Email { get; set; }
        public bool Ativo { get; set; }
        public string? Endereco { get; set; }
        public string? UserId { get; set; }
        public int CargoId { get; set; }
        public string? Cargo { get; set; }
        public string? CargoDescricao { get; set; }
        public int EmpresaId { get; set; }
        public int EstabelecimentoId { get; set; }
        public string? EmpresaRazaoSocial { get; set; }
        public string? EstabelecimentoNomeFantasia { get; set; }
        public byte[]? Avatar { get; set; }
    }
}
