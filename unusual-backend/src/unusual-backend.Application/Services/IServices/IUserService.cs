using unusual_backend.Application.DTOs;

namespace unusual_backend.Application.Services.IServices
{
    public interface IUserService
    {
        Task<UserDTOs.Detail?> GetAdminAsync(CancellationToken ct);
        Task<UserDTOs.Detail?> GetByIdAsync(Guid id, CancellationToken ct);
        Task<UserDTOs.Detail?> GetByEmailAsync(string email, CancellationToken ct);
        Task<Guid> CreateAsync(UserDTOs.CreateRequest req, CancellationToken ct);
        Task<bool> UpdateAsync(Guid userId, UserDTOs.UpdateRequest req, CancellationToken ct);
        Task<UserDTOs.Detail?> ValidatePasswordAsync(string email, string password, CancellationToken ct);
        Task<UserDTOs.LoginResponse> LoginAsync(UserDTOs.LoginRequest req, CancellationToken ct);
        Task LogoutAsync(Guid userId, CancellationToken ct);
    }
}
