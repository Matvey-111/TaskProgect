using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using UserService.Interfaces;
using UserService.Models;

namespace UserService.Servises
{
    public class JwrProvider : IJwtProvider
    {

        private readonly JwtOptions _jwtOptions;
        public JwrProvider(IOptions<JwtOptions> jwtOptions)
        {
            _jwtOptions = jwtOptions.Value;

        }
            
        public string GenerateToken(User user)
        {

            Claim[] claims = [new("userId", user.Id.ToString())];

            var tocken = new JwtSecurityToken(

                 signingCredentials: new SigningCredentials(
                     new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.SecretKey)),
                     SecurityAlgorithms.HmacSha256),
                 claims: claims,
                 audience: _jwtOptions.Audience,
                 issuer: _jwtOptions.Issure,
 
                 expires: DateTime.UtcNow.AddHours(_jwtOptions.ExpiryHours)
             );

            var tokenValue = new JwtSecurityTokenHandler().WriteToken(tocken);

            return tokenValue;
        }
    }
}
