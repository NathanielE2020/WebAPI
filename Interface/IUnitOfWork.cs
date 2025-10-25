namespace WebAPI.Interface
{
    public interface IUnitOfWork : IDisposable
    {
        IUserRepository UserRepository { get; }
        IRefreshTokenRepository ReFreshTokens { get; }
        Task<int> SaveChangesAsync(CancellationToken ct = default);
    }
}
