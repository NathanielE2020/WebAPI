using AutoMapper;
using WebAPI.DTOs;
using WebAPI.Entities;
using WebAPI.Helper;
using WebAPI.Interface;

namespace WebAPI.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserService _userService;
        private readonly ITokenService _tokenService;
        private readonly IMapper _mapper;

        public AuthService(IUnitOfWork unitOfWork, IUserService userService, ITokenService tokenService, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _userService = userService;
            _tokenService = tokenService;
            _mapper = mapper;
        }

        public async Task<AuthResponseDTO> RegisterAsync(RegisterDTO dto, CancellationToken ct = default)
        {
            //Check if email already exist
            var existing = await _unitOfWork.UserRepository.GetByEmailAsync(dto.Email, ct);
            if (existing != null)
                throw new ApplicationException("Email already registerd.");

            var user = _mapper.Map<UserProfile>(dto);

            //hash password
            var (hash, salt) = AppHelper.HashPassword(dto.Password);
            user.Password = hash;
            user.PasswordSalt = salt;
            user.IsActive = true;
            user.CreatedAt = DateTime.UtcNow;

            //Generate JWT + Refreah token
            var accessToken = _tokenService.GenerateAccessToken(user, out var expiresAt);
            var refreshToken = _tokenService.GenerateRefreshToken();
            refreshToken.UserId = user.Id;
            user.RefreshTokens = new List<RefreshToken> { refreshToken };

            await _unitOfWork.UserRepository.AddAsync(user);
            await _unitOfWork.SaveChangesAsync(ct);

            return new AuthResponseDTO
            {
                AccessToken = accessToken.Token,
                RefreshToken = refreshToken.Token,
                ExpiresAt = expiresAt,
                User = _mapper.Map<UserDTO>(user)
            };
        }

        public async Task<AuthResponseDTO> RefreshTokenAsync(string refreshToken, CancellationToken ct = default)
        {
            var token = await _unitOfWork.ReFreshTokens.GetByTokenAsync(refreshToken, ct);
            if (token == null || !token.IsActive)
                throw new ApplicationException("Invalid refresh token.");

            var user = token.User;
            if (user == null)
                throw new ApplicationException("User not found.");
            var accessToken = _tokenService.GenerateAccessToken(user, out var expiresAt);

            return new AuthResponseDTO
            {
                AccessToken = accessToken.Token,
                RefreshToken = refreshToken,
                ExpiresAt = expiresAt,
                User = _mapper.Map<UserDTO>(user)
            };
        }
        public async Task<AuthResponseDTO> LoginAsync(LoginDTO dto, CancellationToken ct = default)
        {
            var user = await _unitOfWork.UserRepository.GetByEmailAsync(dto.Email, ct);
            if (user == null)
                throw new ApplicationException("Invalid email or password.");

            if (!user.IsActive)
                throw new ApplicationException("Account is deactivated. Please contact administrator.");

            //verify password
            if (!AppHelper.VerifyPassword(dto.Password, user.Password, user.PasswordSalt))
                throw new ApplicationException("Invalid email or password.");

            var trackedUser = await _unitOfWork.UserRepository.GetByIdWithTokensAsync(user.Id, ct);

            //Revoking old active refresh tokens
            foreach (var t in user.RefreshTokens.Where(rt => rt.IsActive))
            {
                t.RevokedAt = DateTime.UtcNow;
            }

            //Generate token
            var accessToken = _tokenService.GenerateAccessToken(user, out var expiresAt);
            var refreshToken = _tokenService.GenerateRefreshToken();
            refreshToken.UserId = user.Id;
            user.RefreshTokens.Add(refreshToken);

            trackedUser.LastLoginAt = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync();

            return new AuthResponseDTO
            {
                AccessToken = accessToken.Token,
                RefreshToken = refreshToken.Token,
                ExpiresAt = expiresAt,
                User = _mapper.Map<UserDTO>(user)
            };
        }

        public async Task LogoutAsync(string refreshToken, CancellationToken ct = default)
        {
            // var user = await _unitOfWork.UserRepository.GetByIdWithTokensAsync(id, ct);
            var token = await _unitOfWork.ReFreshTokens.GetByTokenAsync(refreshToken, ct);
            if (token == null || token.RevokedAt != null) return;

            token.RevokedAt = DateTime.UtcNow;

            _unitOfWork.ReFreshTokens.Update(token);

            await _unitOfWork.SaveChangesAsync();
        }

    }
}
