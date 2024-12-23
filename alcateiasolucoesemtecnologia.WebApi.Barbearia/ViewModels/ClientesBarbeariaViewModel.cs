namespace alcateiasolucoesemtecnologia.WebApi.Barbearia.ViewModels
{
    public class ClientesBarbeariaViewModel
    {
        public string? NomeCliente { get; set; }
        public DateTime DataCadastro { get; set; }
        public long ClientesSistemaId { get; set; }
        public string? Contato { get; set; }
        public string? Endereco { get; set; }
        public string? Email { get; set; }
        public int Numero { get; set; }
        public string? Bairro { get; set; }
        public string? Cidade { get; set; }
        public string? Estado { get; set; }
    }
}
