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
                    new Claim(ClaimTypes.Name, usuarios.UserName)
                   
                };


            var userClaims = await _unitOfWork.UsuariosRepository.GetClaimsAsync(usuarios);
            if (userClaims != null)
            {
                claims.AddRange(userClaims);
            }
            
                 // Adicionar claims de roles, caso existam
            var user = await _unitOfWork.UsuariosRepository.FindUserByIdAsync(usuarios.Id);
            
            var roles = await _unitOfWork.UsuariosRepository.GetRolesAsync(user);

            if (roles != null && roles.Any())
            {
                foreach (var role in roles)
                {
                    claims.Add(new Claim(ClaimTypes.Role, role));
                }
            }
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
             issuer: _config["Jwt:Issuer"],
             audience: _config["Jwt:Audience"],
             claims: claims,
             expires: DateTime.UtcNow.AddHours(3), // Expira em 3 horas
             signingCredentials: creds
            
         );

            // Retorna o token como string
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
