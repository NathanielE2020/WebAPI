using WebAPI.DTOs;
using WebAPI.Helper;

namespace WebAPI.Interface
{
    public interface IUserService
    {
        // Registration (public)
        Task<UserDTO> RegisterAsync(RegisterDTO dto, CancellationToken ct = default);

        // Admin or internal create (can differ from Register by skipping confirmations)
        Task<UserDTO> CreateAsync(RegisterDTO dto, CancellationToken ct = default);

        // Read
        Task<PagedResult<UserDTO>> GetAllAsync(int pageNumber, int pageSize, CancellationToken ct = default);
        Task<UserDTO?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<UserDTO?> GetByEmailAsync(string email, CancellationToken ct = default);
        Task<UserDTO?> GetByUserNameAsync(string userName, CancellationToken ct = default);
        Task<IEnumerable<UserDTO>> SearchByNameAsync(string q, int limit = 20, CancellationToken ct = default);

        // Update & delete
        Task<UserDTO?> UpdateAsync(Guid id, UserUpdateDTO dto, CancellationToken ct = default);
        Task<bool> DeleteAsync(Guid id, CancellationToken ct = default);

        // Password & role operations
        Task<ChangePasswordDTO> ChangePasswordAsync(Guid id, string currentPassword, string newPassword, CancellationToken ct = default);
        Task<ResetPasswordDTO> ResetPasswordAsync(Guid id, string newPassword, CancellationToken ct = default); // admin reset
        Task<SetRoleDTO> SetRoleAsync(Guid id, string role, CancellationToken ct = default);
        Task<bool> SetActiveAsync(Guid id, bool isActive, CancellationToken ct = default);

        // Authentication-friendly convenience method
        Task<   UserDTO?> ValidateCredentialsAsync(string email, string password, CancellationToken ct = default);
    }
}
