namespace fourfit.WebApi.Academia.ViewModels.Funcionarios
{
    public class CadastroFuncionarioViewModel
    {
        public int Id { get; set; }
        public string? Foto { get; set; }
        public string? NomeFuncionario { get; set; }
        public string? Rg { get; set; }
        public string? Cpf_Cnpj { get; set; }
        public DateTime DataNascimento { get; set; }
        public string? Celular { get; set; }
        public string? Email { get; set; }
        public bool? Ativo { get; set; }
        public string? Endereco { get; set; }
        public string? UserId { get; set; }
        public int CargoId { get; set; }
        public int EmpresaId { get; set; }
        public int EstabelecimentoId { get; set; }
    }
}
