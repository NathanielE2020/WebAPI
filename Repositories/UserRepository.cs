using Microsoft.EntityFrameworkCore;
using WebAPI.Data;
using WebAPI.Entities;
using WebAPI.Helper;
using WebAPI.Interface;

namespace WebAPI.Repositories
{
    public class UserRepository : GenericRepository<UserProfile>, IUserRepository
    {
        private readonly APIDbContext _context;

        public UserRepository(APIDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<bool> ExistsByEmailAsync(string email, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            var e = email.Trim().ToLower();

            return await _context.Users.AnyAsync(u => u.Email.ToLower() == e, ct);
        }

        public async Task<bool> ExistsByUserNameAsync(string userName, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(userName)) return false;
            var u = userName.Trim().ToLower();
            return await _context.Users.AnyAsync(x => x.UserName.ToLower() == u, ct);
        }

        public async Task<UserProfile> GetByEmailAsync(string email, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(email)) return null;
            var e = email.Trim().ToLower();
            return await _context.Users
                .Include(u => u.RefreshTokens)
                .FirstOrDefaultAsync(u => u.Email.ToLower() == e, ct);
        }

        public async Task<UserProfile> GetByIdWithTokensAsync(Guid id, CancellationToken ct = default)
        {
            return await _context.Users
                .Include(u => u.RefreshTokens)
                .FirstOrDefaultAsync(u => u.Id == id, ct);
        }

        public async Task<UserProfile> GetByUserNameAsync(string userName, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(userName)) return null;
            var u = userName.Trim().ToLower();
            return await _context.Users
                .FirstOrDefaultAsync(x => x.UserName.ToLower() == u, ct);
        }

        public async Task<PagedResult<UserProfile>> GetPagedAsync(int page, int pageSize, CancellationToken ct = default)
        {
            var query = _context.Users
                .OrderBy(u => u.UserName);

            var total = await query.CountAsync(ct);
            var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);

            return new PagedResult<UserProfile>(items, total, page, pageSize);
        }

        public async Task<IEnumerable<UserProfile>> SearchByNameAsync(string name, int limit = 20, CancellationToken ct = default)
        {

            if (string.IsNullOrWhiteSpace(name)) return Array.Empty<UserProfile>();
            var q = name.Trim().ToLower();
            return await _context.Users
                .Where(u => u.UserName.ToLower().Contains(q))
                .OrderBy(u => u.UserName)
                .Take(limit)
                .ToListAsync(ct);
        }
    }
}
