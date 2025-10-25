using WebAPI.DTOs;
using WebAPI.Entities;

namespace WebAPI.Interface
{
    public interface ITokenService
    {
        JWTDTO GenerateAccessToken(UserProfile user, out DateTime expiresAt);
        RefreshToken GenerateRefreshToken();
        Guid? ValidateAccessToken(string token);

    }
}
