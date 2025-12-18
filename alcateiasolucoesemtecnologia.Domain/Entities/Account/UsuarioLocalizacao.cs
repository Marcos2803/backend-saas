namespace alcateiasolucoesemtecnologia.Domain.Entities.Account
{
    public class UsuarioLocalizacao
    {
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }

        public string? Cidade { get; set; }
        public string? Estado { get; set; }
        public string? Pais { get; set; }

        public string? Ip { get; set; }
        public string? Fonte { get; set; }
    }
}
