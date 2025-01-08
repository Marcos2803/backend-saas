using alcateiasolucoesemtecnologia.Domain.Entities.Account;
using alcateiasolucoesemtecnologia.Domain.Entities;

namespace alcateiasolucoesemtecnologia.WebApi.Barbearia.ViewModels
{
    public class ProfilesViewModel
    {

        public int Id { get; set; }
        public string? UserId { get; set; }
        public string? CaminhoAvatar { get; set; }
        public long? BlobId { get; set; }
        public string? RoleId { get; set; }
        public long? EnderecoId { get; set; }
       

    }
}
