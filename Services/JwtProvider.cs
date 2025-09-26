using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SecurityApiKey.Configurations;
using SecurityApiKey.Interfaces;
using SecurityApiKey.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SecurityApiKey.Services
{
    public class JwtProvider : IJwtProvider
    {
        private readonly JwtOptions _options;

        public JwtProvider(IOptions<JwtOptions> options)
        {
            _options = options.Value;
        }

        public async Task<TokenResultDto> GenerateTokenAsync(User user, double expirationSecond, string role)
        {
            var expires = DateTime.UtcNow.AddSeconds(expirationSecond);

            List<Claim> claims =
            [
                new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new(JwtRegisteredClaimNames.UniqueName, user.UserName!),
                new Claim(ClaimTypes.Role, role)
            ];

            var signingCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.SecretKey)),
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                _options.Issuer,
                _options.Audience,
                claims,
                null,
                expires,
                signingCredentials);

            var tokenResult = new JwtSecurityTokenHandler().WriteToken(token);

            return new TokenResultDto
            {
                AccessToken = tokenResult,
                ExpiresIn = expires
            };
        }
    }
}
