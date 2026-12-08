using SportsStore.Core.Interfaces;
using Microsoft.Extensions.Configuration;
using SportsStore.Core.Entities.Identity;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;

namespace SportsStore.Infrastructure.Services
{
    public class TokenServices : ITokenServices
    {
        private readonly IConfiguration _config;
        private readonly SymmetricSecurityKey _key;

        public TokenServices(IConfiguration config)
        {
            _config = config;
            // The same key is used to SIGN (here) and to VERIFY (in Program.cs) -> "symmetric"
            _key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Token:Key"]));
        }

        public string CreateToken(AppUser user, IList<string> roles)
        {
            //claims = facts about the user, stored in the payload
            var claims = new List<Claim> { 
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim(ClaimTypes.Email, user.Email!),
            new Claim(ClaimTypes.GivenName, user.DisplayName)
            };

            foreach (var role in roles)
                claims.Add(new Claim(ClaimTypes.Role, role));
            // makes [Authorize(Roles="Admin")] work
            var cred = new SigningCredentials(_key, SecurityAlgorithms.HmacSha512Signature);
            
            var descriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.Now.AddDays(7),
                SigningCredentials = cred,
                Issuer = _config["Token:Issuer"]
            };

            var handler = new JwtSecurityTokenHandler();
            var token = handler.CreateToken(descriptor);
            return handler.WriteToken(token);
        }
    }
}
