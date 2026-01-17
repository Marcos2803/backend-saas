namespace alcateiasolucoesemtecnologia.Domain.Entities
{
    public class ServicosEstalecimentos
    {
        public int Id { get; set; }
        public string? Servico { get; set; } 
        public int EstalecimentId { get; set; }
        public Estabelecimentos? Estabelecimentos { get; set; }
    }
}
