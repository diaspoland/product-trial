using Alten.eCommerce.Core.Dto;
using Alten.eCommerce.Core.Interfaces.Repositories;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alten.eCommerce.Core.Token
{
    public class JwtService(IUserRepository userRepository, IConfiguration configuration)
    {
        public async Task<LoginResponseDto?> Authenticate(UserLoginDto userLogin)
        {
            if(string.IsNullOrEmpty(userLogin.Email) || string.IsNullOrEmpty(userLogin.Password)) return null;
            var user = await userRepository.GetByEmailAsync(userLogin.Email);
            if(user is null || !PasswordHashHandler.VerifyHashedPassword(user.Password,userLogin.Password!))
                return null;
            
            var issuer = configuration["TokenConfig:Issuer"];
            var audience = configuration["TokenConfig:Audience"];
            var key = configuration["TokenConfig:SigningKey"];
            var expiryInMinutes = configuration.GetValue<int>("TokenConfig:ExpirationMins");
            var tokenExpiryTimeStamp = DateTime.UtcNow.AddMinutes(expiryInMinutes);
            
            var tokenDescriptor = new Microsoft.IdentityModel.Tokens.SecurityTokenDescriptor
            {
                Subject = new System.Security.Claims.ClaimsIdentity(new[]
                {
                    new System.Security.Claims.Claim(JwtRegisteredClaimNames.NameId, user.Id),
                    new System.Security.Claims.Claim(JwtRegisteredClaimNames.Name, user.UserName.ToString()),
                    new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Email, user.Email),
                    new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.GivenName, user.FirstName),
                }),
                Expires = tokenExpiryTimeStamp,
                Issuer = issuer,
                Audience = audience,
                SigningCredentials = new Microsoft.IdentityModel.Tokens.SigningCredentials(
                    new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(Encoding.UTF8.GetBytes(key!)),
                    Microsoft.IdentityModel.Tokens.SecurityAlgorithms.HmacSha256Signature)
            };
            var tokenHandler = new JwtSecurityTokenHandler();
            var securityToken = tokenHandler.CreateToken(tokenDescriptor);
            var token = tokenHandler.WriteToken(securityToken);

            return new LoginResponseDto
            {
                UserName = user.UserName,
                ExpiresIn = (int)(tokenExpiryTimeStamp.Subtract(DateTime.UtcNow)).TotalSeconds,
                AccessToken = token
            };
        }
    }
}
