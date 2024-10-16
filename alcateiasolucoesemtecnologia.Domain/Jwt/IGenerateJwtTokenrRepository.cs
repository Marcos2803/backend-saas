using alcateiasolucoesemtecnologia.Domain.Entities.Account;

namespace alcateiasolucoesemtecnologia.Domain.Jwt
{
    public interface IGenerateJwtTokenrRepository
    {
        Task<string> CreateToken(Usuarios usuarios);
    }
}
