namespace alcateiasolucoesemtecnologia.Domain.Entities
{
    public class UsuarioEstabelecimentoCargosLst
    {
        public int CargoId { get; set; }
        public string? Cargo { get; set; }
        public string? Descricao { get; set; }
        public bool Ativo { get; set; }
        public ICollection<UsuarioEstabelecimento>? UsuarioEstabelecimento { get; set; }
    }
}
