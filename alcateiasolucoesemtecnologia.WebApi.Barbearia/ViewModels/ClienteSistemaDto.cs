namespace alcateiasolucoesemtecnologia.WebApi.Barbearia.ViewModels
{
    public class ClienteSistemaDto
    {
        public long Id { get; set; }
        public DateTime DataCadastro { get; set; }
        public string? NomeFantasia { get; set; }
        public string? Email { get; set; }
        public string? NomeProprietario { get; set; }
        public ClienteSistemaUsuariosDto? ClienteSistemaUsuario { get; set; }
    }
    public class ClienteSistemaUsuariosDto
    {
        public string UserId { get; set; } = string.Empty;
        public string? PrimeiroNome { get; set; }
        public string? UltimoNome { get; set; }
    }
}
