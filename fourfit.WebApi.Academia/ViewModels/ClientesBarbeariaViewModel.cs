namespace fourfit.WebApi.Academia.ViewModels
{
    public class ClientesAcademiaViewModel
    {
        public long Id { get; set; }
        public string? NomeCliente { get; set; }
        public DateTime DataCadastro { get; set; }
        public string? UserId { get; set; }
        public int EmpresaId { get; set; }
        public int EstabelecimentoId { get; set; }
        public string? Contato { get; set; }
        public string? Endereco { get; set; }
        public string? Email { get; set; }
        public int Numero { get; set; }
        public string? Bairro { get; set; }
        public string? Cidade { get; set; }
        public string? Estado { get; set; }
        public string? Cep { get; set; }
    }
}
