using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
namespace CompanyUsersSystem.Services
{
    public class TokenServices
    {
        public readonly string key = "b483b613cff5dcc5c24bed1f8a5489a83d2f87845b899fa9886ccd2475fd47b7";
        public string GenerateAccessToken(string username)
        {
            var claims = new[] {new Claim(ClaimTypes.Name,username)};
            var creds = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(claims: claims,expires:DateTime.UtcNow.AddMinutes(1),signingCredentials:creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public string GenerateRefreshToken()
        {
            return Guid.NewGuid().ToString();
        }
    }
}
