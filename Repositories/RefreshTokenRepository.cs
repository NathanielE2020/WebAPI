using Microsoft.EntityFrameworkCore;
using WebAPI.Data;
using WebAPI.Entities;
using WebAPI.Interface;

namespace WebAPI.Repositories
{
    public class RefreshTokenRepository : GenericRepository<RefreshToken>, IRefreshTokenRepository
    {
        public RefreshTokenRepository(APIDbContext context) : base(context)
        {
        }

        public async Task AddAsync(RefreshToken token, CancellationToken ct = default)
        {
            await _context.RefreshTokens.AddAsync(token, ct);
        }

        public async Task<IEnumerable<RefreshToken>> GetActiveByUserIdAsync(Guid userId, CancellationToken ct = default)
        {
            //return await _context.RefreshTokens
            return await _dbSet
                .Where(t => t.UserId == userId && t.RevokedAt == null && t.ExpiresAt > DateTime.UtcNow)
                .ToListAsync();
        }

        public async Task<RefreshToken> GetByTokenAsync(string token, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(token)) return null;

            //return await _context.RefreshTokens
            return await _dbSet
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.Token == token, ct);
        }

        public async Task RemoveAsync(RefreshToken token, CancellationToken ct = default)
        {
            _context.RefreshTokens.Remove(token);
            await Task.CompletedTask;
        }

        public async Task RemoveExpiredAsync(CancellationToken ct = default)
        {
            var expired = await _context.RefreshTokens
                .Where(t => t.ExpiresAt < DateTime.UtcNow)
                .ToListAsync(ct);

            if (expired.Any())
            {
                _context.RefreshTokens.RemoveRange(expired);
            }
        }

        public async Task RevokeAsync(RefreshToken token, CancellationToken ct = default)
        {
            token.RevokedAt = DateTime.UtcNow;
            //if(!string.IsNullOrEmpty(replacedByToken))
            //    token.ReplacedByToken = replacedByToken;

            _context.RefreshTokens.Update(token);
            await Task.CompletedTask;
        }

        public void Update(RefreshToken token)
        {
            _dbSet.Update(token); //_context.RefreshTokens.Update(token);
        }
    }
}
