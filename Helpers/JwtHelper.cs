using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using NexuxJob.API.Models;
using Microsoft.IdentityModel.Tokens;

namespace ConexionLaboralIT.API.Helpers
{
    public static class JwtHelper
    {
        public static string GenerateToken(Usuario usuario, IConfiguration config)
        {
            // Obtenemos la clave secreta desde appsettings.json
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:TokenKey"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);

            // Definimos los Claims (datos que viajan dentro del token)
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(ClaimTypes.Email, usuario.Email),
                new Claim(ClaimTypes.Role, usuario.Role) // Vital para autorizar rutas
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.Now.AddDays(7), // El token dura una semana
                SigningCredentials = creds
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }
    }
}