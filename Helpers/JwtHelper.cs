using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using NexuxJob.API.Models;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Configuration;

namespace NexuxJob.API.Helpers
{
    public static class JwtHelper
    {
        public static string GenerateToken(Usuario usuario, IConfiguration config)
        {
            // CORRECCIÓN CLAVE: Debe coincidir con la estructura de tu appsettings.json
            var tokenKey = config["Secrets:JWT"];

            if (string.IsNullOrEmpty(tokenKey))
                throw new Exception("JWT TokenKey no configurada en appsettings.json");

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(tokenKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(ClaimTypes.Email, usuario.Email),
                new Claim(ClaimTypes.Role, usuario.Role)
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.Now.AddDays(7),
                SigningCredentials = creds
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }
    }
}