using WebAPI.Entities;

namespace WebAPI.Interface
{
    public interface IRefreshTokenRepository
    {
        Task AddAsync(RefreshToken token, CancellationToken ct = default);
        Task<RefreshToken?> GetByTokenAsync(string token, CancellationToken ct = default);
        Task<IEnumerable<RefreshToken>> GetActiveByUserIdAsync(Guid userId, CancellationToken ct = default);
        void Update(RefreshToken token);
        Task RemoveAsync(RefreshToken token, CancellationToken ct = default);
        Task RevokeAsync(RefreshToken token, CancellationToken ct = default);
        Task RemoveExpiredAsync(CancellationToken ct = default);
    }
}
