
using System.Diagnostics.Eventing.Reader;

namespace alcateiasolucoesemtecnologia.WebApi.Barbearia.ViewModels
{
    public class ProfilesViewModel
    {

        public int Id { get; set; }
        public string? UserId { get; set; }
        public string? CaminhoAvatar { get; set; }
        public int? BlobId { get; set; }
        public string? Blobs { get; set; }
        public string? RoleId { get; set; }
        public long? EnderecoId { get; set; }
        public long? GenerosId { get; set; }
        #region Usuarios
        public string? PrimeiroNome { get; set; }
        public string? UltimoNome { get; set; }
        public string? Email { get; set; }
        #endregion
        #region Endereço
        public string? Endereco { get; set; }
        public int Numero { get; set; }
        public string? Bairro { get; set; }
        public string? Cidade { get; set; }
        public string? Estado { get; set; }
        #endregion


    }
        
}
