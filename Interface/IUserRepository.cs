using WebAPI.Entities;
using WebAPI.Helper;

namespace WebAPI.Interface
{
    public interface IUserRepository : IGenericRepository<UserProfile>
    {
        Task<UserProfile> GetByEmailAsync(string email, CancellationToken ct = default);
        Task<UserProfile> GetByUserNameAsync(string userName, CancellationToken ct = default);
        Task<UserProfile> GetByIdWithTokensAsync(Guid id, CancellationToken ct = default);
        Task<PagedResult<UserProfile>> GetPagedAsync(int page, int pageSize, CancellationToken ct = default);
        Task<IEnumerable<UserProfile>> SearchByNameAsync(string name, int limit = 20, CancellationToken ct = default);
        Task<bool> ExistsByEmailAsync(string email, CancellationToken ct = default);
        Task<bool> ExistsByUserNameAsync(string userName, CancellationToken ct = default);
    }
}
