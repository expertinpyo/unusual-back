using Microsoft.EntityFrameworkCore;
using unusual_backend.Domain.Entities;
using unusual_backend.Domain.Repositories;
using unusual_backend.Infrastructure.Data;

namespace unusual_backend.Infrastructure.Repos
{
    public class StudyRecordRepository : IStudyRecordRepository
    {
        private readonly AppDbContext _db;

        public StudyRecordRepository(AppDbContext db)
        {
            _db = db;
        }

        public Task<StudyRecord?> GetAsync(Guid userId, Guid wordId, CancellationToken ct)
            => _db.StudyRecords
                .FirstOrDefaultAsync(x => x.UserId == userId && x.WordId == wordId, ct);

        public Task<List<StudyRecord>> GetDueListAsync(Guid userId, DateTime nowUtc, int take, CancellationToken ct)
        {
            return _db.StudyRecords
                .AsNoTracking()
                .Include(x => x.Word)
                .Where(x => x.UserId == userId && x.NextReviewDate <= nowUtc)
                .OrderBy(x => x.NextReviewDate)
                .Take(take)
                .ToListAsync(ct);
        }

        public Task<List<StudyRecord>> GetDueListByDeckAsync(Guid userId, Guid deckId, DateTime nowUtc, int take, CancellationToken ct)
        {
            return _db.StudyRecords
                .AsNoTracking()
                .Include(x => x.Word)
                .Where(x => x.UserId == userId && x.Word.DeckId == deckId && x.NextReviewDate <= nowUtc)
                .OrderByDescending(x => x.Word.Weight)
                .ThenBy(x => x.NextReviewDate)
                .Take(take)
                .ToListAsync(ct);
        }

        public Task<List<StudyRecord>> GetAllDueByDeckAsync(Guid userId, Guid deckId, DateTime nowUtc, CancellationToken ct)
        {
            return _db.StudyRecords
                .AsNoTracking()
                .Include(x => x.Word)
                .Where(x => x.UserId == userId && x.Word.DeckId == deckId && x.NextReviewDate <= nowUtc)
                .ToListAsync(ct);
        }

        public Task<int> CountStudiedByDeckAsync(Guid userId, Guid deckId, CancellationToken ct)
        {
            return _db.StudyRecords
                .AsNoTracking()
                .CountAsync(x => x.UserId == userId && x.Word.DeckId == deckId, ct);
        }

        public Task<int> CountStudiedTodayByDeckAsync(Guid userId, Guid deckId, DateTime todayUtcStart, CancellationToken ct)
        {
            var todayUtcEnd = todayUtcStart.AddDays(1);
            return _db.StudyRecords
                .AsNoTracking()
                .CountAsync(x => x.UserId == userId
                    && x.Word.DeckId == deckId
                    && x.LastStudiedAt >= todayUtcStart
                    && x.LastStudiedAt < todayUtcEnd, ct);
        }

        public Task<int> CountNewStudiedTodayByDeckAsync(Guid userId, Guid deckId, DateTime todayUtcStart, CancellationToken ct)
        {
            var todayUtcEnd = todayUtcStart.AddDays(1);
            return _db.StudyRecords
                .AsNoTracking()
                .CountAsync(x => x.UserId == userId
                    && x.Word.DeckId == deckId
                    && x.CreatedAt >= todayUtcStart
                    && x.CreatedAt < todayUtcEnd, ct);
        }

        public Task<int> CountReviewsDoneTodayByDeckAsync(Guid userId, Guid deckId, DateTime todayUtcStart, CancellationToken ct)
        {
            var todayUtcEnd = todayUtcStart.AddDays(1);
            return _db.StudyRecords
                .AsNoTracking()
                .CountAsync(x => x.UserId == userId
                    && x.Word.DeckId == deckId
                    && x.LastStudiedAt >= todayUtcStart
                    && x.LastStudiedAt < todayUtcEnd
                    && x.CreatedAt < todayUtcStart, ct);
        }

        public Task<int> CountDueByDeckAsync(Guid userId, Guid deckId, DateTime nowUtc, CancellationToken ct)
        {
            return _db.StudyRecords
                .AsNoTracking()
                .CountAsync(x => x.UserId == userId && x.Word.DeckId == deckId && x.NextReviewDate <= nowUtc, ct);
        }

        public async Task AddAsync(StudyRecord record, CancellationToken ct)
        {
            _db.StudyRecords.Add(record);
            await _db.SaveChangesAsync(ct);
        }

        public async Task UpdateAsync(StudyRecord record, CancellationToken ct)
        {
            _db.StudyRecords.Update(record);
            await _db.SaveChangesAsync(ct);
        }

        public async Task InsertOrUpdateAsync(StudyRecord record, CancellationToken ct)
        {
            var existing = await this.GetAsync(record.UserId, record.WordId, ct);

            if (existing is null)
            {
                _db.StudyRecords.Add(record);
            }
            else
            {
                existing.ApplySm2(2); // default Normal quality
                _db.StudyRecords.Update(existing);
            }

            await _db.SaveChangesAsync(ct);
        }
    }
}
