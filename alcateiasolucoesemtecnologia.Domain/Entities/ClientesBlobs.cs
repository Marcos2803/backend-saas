using alcateiasolucoesemtecnologia.Domain.Entities.Account;
using System.Text.Json.Serialization;

namespace alcateiasolucoesemtecnologia.Domain.Entities
{
    public class ClientesBlobs
    {
        public long Id { get; set; }
        public int? TipoBlobsId { get; set; }
        public TipoBlobs? TipoBlobs { get; set; }
        public byte[]? Blobs { get; set; }
        public ICollection<Profiles>? Profiles { get; set; }

    }
}
