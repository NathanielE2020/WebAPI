using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using WebAPI.Configuration;
using WebAPI.DTOs;
using WebAPI.Entities;
using WebAPI.Interface;

namespace WebAPI.Services
{
    public class TokenService : ITokenService
    {
        private readonly JWTSettings _jwtSettings;
        public TokenService(IOptions<JWTSettings> jwtOptions)
        {
            _jwtSettings = jwtOptions.Value ?? throw new ArgumentNullException(nameof(jwtOptions));
        }

        public JWTDTO GenerateAccessToken(UserProfile user, out DateTime expiresAt)
        {
            if (string.IsNullOrWhiteSpace(_jwtSettings.SecretKey))
                throw new ApplicationException("JWT Secret missing");

            expiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpiryMinutes);


            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);


            //Claims
            var claims = new List<Claim>
            {
                new  Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.Role, user.Role)
            };


            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: expiresAt,
                signingCredentials: creds
            );

            return new JWTDTO
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                ValidTo = expiresAt,

            };
        }

        public RefreshToken GenerateRefreshToken()
        {
            var randomByte = new byte[64];

            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomByte);

            return new RefreshToken
            {
                Token = Convert.ToBase64String(randomByte),
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddDays(7),
            };
        }

        public Guid? ValidateAccessToken(string token)
        {
            try
            {
                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));


                var parameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = _jwtSettings.Issuer,
                    ValidAudience = _jwtSettings.Audience,
                    IssuerSigningKey = key,
                    ClockSkew = TimeSpan.Zero
                };

                var handler = new JwtSecurityTokenHandler();
                var principle = handler.ValidateToken(token, parameters, out var validatedToken);

                // Return userId from claims
                var userId = principle.FindFirstValue(JwtRegisteredClaimNames.Sub);
                return string.IsNullOrEmpty(userId) ? null : Guid.Parse(userId);
            }
            catch
            {
                return null;
            }
        }
    }
}
