using AutoMapper;
using WebAPI.DTOs;
using WebAPI.Entities;
using WebAPI.Helper;
using WebAPI.Interface;

namespace WebAPI.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public UserService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<UserDTO> RegisterAsync(RegisterDTO dto, CancellationToken ct = default)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));

            if (await _unitOfWork.UserRepository.ExistsByEmailAsync(dto.Email, ct))
                throw new InvalidOperationException("Email already in use.");


            if (await _unitOfWork.UserRepository.ExistsByUserNameAsync(dto.UserName, ct))
                throw new InvalidOperationException("Username already in use.");

            var (hash, salt) = AppHelper.HashPassword(dto.Password);

            var user = _mapper.Map<UserProfile>(dto);
            user.Id = Guid.NewGuid();
            user.Password = hash;
            user.PasswordSalt = salt;
            user.CreatedAt = DateTime.UtcNow;
            user.IsActive = false;

            await _unitOfWork.UserRepository.AddAsync(user);
            await _unitOfWork.SaveChangesAsync(ct);
            return _mapper.Map<UserDTO>(user);
        }

        public async Task<UserDTO> CreateAsync(RegisterDTO dto, CancellationToken ct = default)
        {
            //Admin style to create users same as register
            return await RegisterAsync(dto, ct);
        }

        public async Task<PagedResult<UserDTO>> GetAllAsync(int pageNumber, int pageSize, CancellationToken ct = default)
        {
            var paged = await _unitOfWork.UserRepository.GetPagedAsync(pageNumber, pageSize, ct);
            var mapped = paged.Items.Select(u => _mapper.Map<UserDTO>(u));

            return new PagedResult<UserDTO>(mapped, paged.TotalCount, paged.PageNumber, paged.PageSize);
        }

        public async Task<UserDTO> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            var user = await _unitOfWork.UserRepository.GetByIdWithTokensAsync(id, ct);
            return user == null ? null : _mapper.Map<UserDTO>(user);
        }

        public async Task<UserDTO> GetByEmailAsync(string email, CancellationToken ct = default)
        {
            var user = await _unitOfWork.UserRepository.GetByEmailAsync(email, ct);
            return user == null ? null : _mapper.Map<UserDTO>(user);
        }

        public async Task<UserDTO> GetByUserNameAsync(string userName, CancellationToken ct = default)
        {
            var user = await _unitOfWork.UserRepository.GetByUserNameAsync(userName, ct);
            return user == null ? null : _mapper.Map<UserDTO>(user);
        }

        public async Task<IEnumerable<UserDTO>> SearchByNameAsync(string q, int limit = 20, CancellationToken ct = default)
        {
            var user = await _unitOfWork.UserRepository.SearchByNameAsync(q, limit, ct);
            return user.Select(u => _mapper.Map<UserDTO>(u));
        }

        public async Task<UserDTO> UpdateAsync(Guid id, UserUpdateDTO dto, CancellationToken ct = default)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));

            //Fetch tracked entity
            var user = await _unitOfWork.UserRepository.GetByIdWithTokensAsync(id, ct);
            if (user == null) return null;

            //if email/username are chaging, ensure unique
            if (!string.IsNullOrWhiteSpace(dto.Email) && !string.Equals(dto.Email, user.Email, StringComparison.OrdinalIgnoreCase))
            {
                if (await _unitOfWork.UserRepository.ExistsByEmailAsync(dto.Email, ct))
                    throw new InvalidOperationException("Email already in use.");
            }

            if (!string.IsNullOrWhiteSpace(dto.UserName) && !string.Equals(dto.UserName, user.UserName, StringComparison.OrdinalIgnoreCase))
            {
                if (await _unitOfWork.UserRepository.ExistsByUserNameAsync(dto.UserName, ct))
                    throw new InvalidOperationException("Username already in use.");
            }

            //Map non-null properties from dto onto user (configure AutoMapper so null members are ignored)
            _mapper.Map(dto, user);

            _unitOfWork.UserRepository.Update(user);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<UserDTO>(dto);
        }

        public async Task<bool> DeleteAsync(Guid id, CancellationToken ct = default)
        {
            var user = await _unitOfWork.UserRepository.GetByIdWithTokensAsync(id, ct);
            if (user == null) return false;

            _unitOfWork.UserRepository.Remove(user);
            await _unitOfWork.SaveChangesAsync(ct);
            return true;
        }

        public async Task<ChangePasswordDTO> ChangePasswordAsync(Guid id, string currentPassword, string newPassword, CancellationToken ct = default)
        {
            if (string.IsNullOrEmpty(currentPassword)) throw new ArgumentNullException(nameof(currentPassword));
            if (string.IsNullOrEmpty(newPassword)) throw new ArgumentNullException(nameof(newPassword));

            var user = await _unitOfWork.UserRepository.GetByIdWithTokensAsync(id, ct);
            if (user == null) throw new ApplicationException("User not found.");

            //verify
            if (!AppHelper.VerifyPassword(currentPassword, user.Password, user.PasswordSalt))
                throw new ApplicationException("Current password is incorrect.");

            var (hash, salt) = AppHelper.HashPassword(newPassword);
            user.Password = hash;
            user.PasswordSalt = salt;

            _unitOfWork.UserRepository.Update(user);
            await _unitOfWork.SaveChangesAsync(ct);
            return _mapper.Map<ChangePasswordDTO>(user);
        }

        public async Task<ResetPasswordDTO> ResetPasswordAsync(Guid id, string newPassword, CancellationToken ct = default)
        {
            if (string.IsNullOrEmpty(newPassword)) throw new ArgumentNullException(nameof(newPassword));

            var user = await _unitOfWork.UserRepository.GetByIdWithTokensAsync(id, ct);
            if (user == null) throw new ApplicationException("User not found.");

            var (hash, salt) = AppHelper.HashPassword(newPassword);
            user.Password = hash;
            user.PasswordSalt = salt;

            _unitOfWork.UserRepository.Update(user);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<ResetPasswordDTO>(user);
        }

        public async Task<SetRoleDTO> SetRoleAsync(Guid id, string role, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(role)) throw new ArgumentNullException(nameof(role));

            var user = await _unitOfWork.UserRepository.GetByIdWithTokensAsync(id, ct);
            if (user == null) throw new ApplicationException("User not found.");

            user.Role = role;
            _unitOfWork.UserRepository.Update(user);
            await _unitOfWork.SaveChangesAsync();

            return new SetRoleDTO { Role = role };
        }

        public async Task<bool> SetActiveAsync(Guid id, bool isActive, CancellationToken ct = default)
        {
            var user = await _unitOfWork.UserRepository.GetByIdWithTokensAsync(id, ct);
            if (user == null) return false;

            user.IsActive = isActive;
            _unitOfWork.UserRepository.Update(user);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<UserDTO> ValidateCredentialsAsync(string email, string password, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(password)) return null;

            var user = await _unitOfWork.UserRepository.GetByEmailAsync(email, ct);
            if (user == null || !user.IsActive) return null;

            if (!AppHelper.VerifyPassword(password, user.Password, user.PasswordSalt)) return null;

            return _mapper.Map<UserDTO>(user);
        }
    }
}
