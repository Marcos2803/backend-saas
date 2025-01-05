namespace alcateiasolucoesemtecnologia.Domain.Entities
{
    public class TipoBlobs
    {
        public int Id { get; set; }
        public string? Tipo { get; set; } 
        public ICollection<ClientesBlobs>? ClientesBlobs { get; set; }
    }
}
