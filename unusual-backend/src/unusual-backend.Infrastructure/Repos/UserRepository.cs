using Microsoft.EntityFrameworkCore;
using unusual_backend.Domain.Entities;
using unusual_backend.Domain.Repositories;
using unusual_backend.Infrastructure.Data;

namespace unusual_backend.Infrastructure.Repos
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _db;

        public UserRepository(AppDbContext db)
        {
            _db = db;
        }

        public Task<User?> GetByIdAsync(Guid id, CancellationToken ct)
            => _db.Users.FirstOrDefaultAsync(x => x.Id == id, ct);

        public Task<User?> GetByEmailAsync(string email, CancellationToken ct)
            => _db.Users.FirstOrDefaultAsync(x => x.Email == email, ct);

        public Task<User?> GetAdmin(CancellationToken ct)
            => _db.Users.FirstOrDefaultAsync(x => x.Email.Contains("admin"), ct);


        public async Task AddAsync(User user, CancellationToken ct)
        {
            _db.Users.Add(user);
            await _db.SaveChangesAsync(ct);
        }

        public async Task UpdateAsync(User user, CancellationToken ct)
        {
            _db.Users.Update(user);
            await _db.SaveChangesAsync(ct);
        }
    }
}
