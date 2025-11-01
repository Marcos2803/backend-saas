namespace alcateiasolucoesemtecnologia.Domain.Entities
{
    public class UsuarioEstabelecimento
    {
        public int UsuarioEstabelecimentoId { get; set; }
        public string? UsuarioId { get; set; }
        public int EstabelecimentoId { get; set; }
        public int CargoId { get; set; }
        public DateTime? DataCadastro { get; set; }
        public DateTime? DataAt { get; set; }
        public bool Ativo { get; set; }

    }
}
