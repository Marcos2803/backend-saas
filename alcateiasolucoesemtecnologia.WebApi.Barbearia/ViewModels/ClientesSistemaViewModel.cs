namespace alcateiasolucoesemtecnologia.WebApi.Barbearia.ViewModels
{
    public class ClientesSistemaViewModel
    {
        public string? NomeFantasia { get; set; }
        public string? NomeProprietario { get; set; }
        public string? Email { get; set; }
        public string? Site { get; set; }
        public string? Cnpj { get; set; }
        public string? CnpjMask { get; set; }
        public string? Contato { get; set; }
        public string? Endereco { get; set; }
        public int Numero { get; set; }
        public string? Bairro { get; set; }
        public string? Cidade { get; set; }
        public string? Estado { get; set; }
        public string? CEP { get; set; }
        public bool Ativo{get; set; }
        public long? QuantidadeFuncionarios { get; set; }
    }
}
