using alcateiasolucoesemtecnologia.Domain.Entities.Account;
using alcateiasolucoesemtecnologia.Domain.Intefaces;
using alcateiasolucoesemtecnologia.Domain.Jwt;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace alcateiasolucoesemtecnologia.Repositories.Repository.Jwt
{
    public class GeneratorJwtTokenRepository : IGenerateJwtTokenrRepository
    {
        private readonly IConfiguration _config;
        private readonly IUnitOfWork _unitOfWork;
      

        public GeneratorJwtTokenRepository(IConfiguration config, 
            IUnitOfWork unitOfWork)
        {
            _config = config;
            _unitOfWork = unitOfWork;
           
        }
        public async Task<string> CreateToken(Usuarios usuarios)
         {
            var claims = new List<Claim>
                {
                    new Claim(JwtRegisteredClaimNames.Sub, usuarios.Id.ToString()), // ID do usuário
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()), // ID único do token
                    new Claim(ClaimTypes.NameIdentifier, usuarios.Id.ToString()),
                    new Claim(ClaimTypes.Name, usuarios.UserName),
                                                           
                };

            var user = await _unitOfWork.UsuariosRepository.FindUserByEmailAsync(usuarios.UserName);
            if (user == null)
            {
                throw new InvalidOperationException("Usuário não encontrado.");
            }
            var userClaims = await _unitOfWork.UsuariosRepository.GetClaimsAsync(user);
            if (userClaims != null)
            {
                claims.AddRange(userClaims);
            }
                                       
            
            var roles = await _unitOfWork.UsuariosRepository.GetRoles(user);

            if (roles != null && roles.Any())
            {
                foreach (var role in roles)
                {
                    claims.Add(new Claim(ClaimTypes.Role, role));
                }
            }

            var nomeCompleto = $"{user.PrimeiroNome} {user.UltimoNome}".Trim();

            if (!string.IsNullOrWhiteSpace(nomeCompleto))
            {
                claims.Add(new Claim("FullName", nomeCompleto));
            }
           
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            if (key == null || key.KeySize <= 0)
            {
                throw new InvalidOperationException("Chave de segurança inválida ou não configurada.");
            }
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
             issuer: _config["Jwt:Issuer"],
             audience: _config["Jwt:Audience"],
             claims: claims,
             
             expires: DateTime.UtcNow.AddHours(1), // Expira em 3 horas
             signingCredentials: creds
            
         );

            // Retorna o token como string
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
