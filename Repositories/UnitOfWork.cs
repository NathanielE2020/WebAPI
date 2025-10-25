using WebAPI.Data;
using WebAPI.Interface;

namespace WebAPI.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly APIDbContext _context;

        public IUserRepository _UserRepository;
        public IRefreshTokenRepository _ReFreshTokens { get; }

        public UnitOfWork(APIDbContext context, IUserRepository UserRepository, IRefreshTokenRepository ReFreshTokens)
        {
            _context = context;
            _UserRepository = UserRepository;
            _ReFreshTokens = ReFreshTokens;
        }

        public IUserRepository UserRepository => _UserRepository;
        public IRefreshTokenRepository ReFreshTokens => _ReFreshTokens;

        public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
            return await _context.SaveChangesAsync(ct);
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
