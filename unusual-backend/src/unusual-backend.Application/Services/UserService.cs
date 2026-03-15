using unusual_backend.Application.DTOs;
using unusual_backend.Application.Mapper;
using unusual_backend.Application.Services.IServices;
using unusual_backend.Domain.Entities;
using unusual_backend.Domain.Repositories;

namespace unusual_backend.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;

        public UserService(IUserRepository repo)
        {
            _repo = repo;
        }

        public async Task<UserDTOs.Detail?> GetAdminAsync(CancellationToken ct)
        {
            var user = await _repo.GetAdmin(ct);
            if (user is null) return null;
            return user.ToDetail();
        }

        public async Task<UserDTOs.Detail?> GetByIdAsync(Guid id, CancellationToken ct)
        {
            var user = await _repo.GetByIdAsync(id, ct);
            if (user is null) return null;
            return user.ToDetail();
        }

        public async Task<UserDTOs.Detail?> GetByEmailAsync(string email, CancellationToken ct)
        {
            var user = await _repo.GetByEmailAsync(email, ct);
            if (user is null) return null;
            return user.ToDetail();
        }

        public async Task<Guid> CreateAsync(UserDTOs.CreateRequest req, CancellationToken ct)
        {
            var passwordHash = string.IsNullOrEmpty(req.Password)
                ? ""
                : BCrypt.Net.BCrypt.HashPassword(req.Password);

            var entity = new User(
                email: req.Email,
                passwordHash: passwordHash,
                targetLanguage: req.TargetLanguage
            );

            await _repo.AddAsync(entity, ct);
            return entity.Id;
        }

        public async Task<bool> UpdateAsync(Guid userId, UserDTOs.UpdateRequest req, CancellationToken ct)
        {
            var entity = await _repo.GetByIdAsync(userId, ct);
            if (entity is null) return false;

            entity.UpdateTargetLanguage(req.TargetLanguage);
            await _repo.UpdateAsync(entity, ct);

            return true;
        }

        public async Task<UserDTOs.Detail?> ValidatePasswordAsync(string email, string password, CancellationToken ct)
        {
            var user = await _repo.GetByEmailAsync(email, ct);
            if (user is null) return null;

            if (string.IsNullOrEmpty(user.PasswordHash)) return null;

            if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash)) return null;

            return user.ToDetail();
        }

        public Task<UserDTOs.LoginResponse> LoginAsync(UserDTOs.LoginRequest req, CancellationToken ct)
        {
            throw new NotImplementedException("Login is not yet implemented.");
        }

        public Task LogoutAsync(Guid userId, CancellationToken ct)
        {
            throw new NotImplementedException("Logout is not yet implemented.");
        }
    }
}
