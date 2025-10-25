using WebAPI.DTOs;

namespace WebAPI.Interface
{
    public interface IAuthService
    {
        Task<AuthResponseDTO> RegisterAsync(RegisterDTO dto, CancellationToken ct = default);
        Task<AuthResponseDTO> LoginAsync(LoginDTO dto, CancellationToken ct = default);
        Task<AuthResponseDTO> RefreshTokenAsync(string refreshToken, CancellationToken ct = default);
        Task LogoutAsync(string refreshToken, CancellationToken ct = default);
    }
}
