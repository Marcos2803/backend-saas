namespace alcateiasolucoesemtecnologia.WebApi.Barbearia.ViewModels
{
    public class AtualizarEnderecoClienteViewModel
    {
        public int EnderecoId { get; set; }
        public string? Email { get; set; }
        public string? Endereco { get; set; }
        public int Numero { get; set; }
        public string? Bairro { get; set; }
        public string? Cidade { get; set; }
        public string? Estado { get; set; }
    }
}
