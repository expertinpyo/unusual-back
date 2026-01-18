using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
                .Include(x => x.Word) // Join - Words
                .Where(x => x.UserId == userId && x.NextReviewDate <= nowUtc)
                .OrderBy(x => x.NextReviewDate)
                .Take(take)
                .ToListAsync(ct);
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

        public async Task UpsertAsync(StudyRecord record, CancellationToken ct)
        {
            var existing = await this.GetAsync(record.UserId, record.WordId, ct);

            if (existing is null)
            {
                _db.StudyRecords.Add(record);
            }
            else
            {
                existing.MarkStudied(
                    nextReviewDate: record.NextReviewDate,
                    interval: record.Interval,
                    easeFactor: record.EaseFactor,
                    repetitionCount: record.RepetitionCount
                );

                _db.StudyRecords.Update(existing);
            }

            await _db.SaveChangesAsync(ct);
        }
    }
}
