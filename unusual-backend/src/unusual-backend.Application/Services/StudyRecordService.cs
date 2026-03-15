using unusual_backend.Application.DTOs;
using unusual_backend.Application.Mapper;
using unusual_backend.Application.Services.IServices;
using unusual_backend.Domain.Entities;
using unusual_backend.Domain.Repositories;

namespace unusual_backend.Application.Services
{
    public class StudyRecordService : IStudyRecordService
    {
        private readonly IStudyRecordRepository _repo;
        private readonly IWordRepository _wordRepo;
        private readonly IUserRepository _userRepo;

        public StudyRecordService(IStudyRecordRepository repo, IWordRepository wordRepo, IUserRepository userRepo)
        {
            _repo = repo;
            _wordRepo = wordRepo;
            _userRepo = userRepo;
        }

        public async Task<StudyRecordDTOs.Item?> GetAsync(Guid userId, Guid wordId, CancellationToken ct)
        {
            var record = await _repo.GetAsync(userId, wordId, ct);
            if (record is null) return null;
            return record.ToItem();
        }

        public async Task<List<StudyRecordDTOs.DueItem>> GetDueListAsync(Guid userId, int take, CancellationToken ct)
        {
            var records = await _repo.GetDueListAsync(userId, DateTime.UtcNow, take, ct);
            return records.Select(r => r.ToDueItem()).ToList();
        }

        public async Task<Guid> UpsertAsync(StudyRecordDTOs.UpdateRequest req, CancellationToken ct)
        {
            var existing = await _repo.GetAsync(req.UserId, req.WordId, ct);

            if (existing is null)
            {
                var entity = new StudyRecord(req.UserId, req.WordId);
                entity.ApplySm2(req.Quality);
                await _repo.AddAsync(entity, ct);
                return entity.Id;
            }
            else
            {
                existing.ApplySm2(req.Quality);
                await _repo.UpdateAsync(existing, ct);
                return existing.Id;
            }
        }

        public async Task<List<StudyRecordDTOs.DueItem>> GetStudyQueueAsync(Guid userId, Guid deckId, int limit, CancellationToken ct)
        {
            var now = DateTime.UtcNow;

            // 1. Due records (review) - ALL due reviews, shuffled by dynamic priority score
            var dueRecords = await _repo.GetAllDueByDeckAsync(userId, deckId, now, ct);
            var shuffledReviews = PriorityWeightedShuffle(dueRecords, now);
            var result = shuffledReviews.Select(r => r.ToDueItem()).ToList();

            // 2. New words - limit minus today's already-studied new words
            var todayUtcStart = DateTime.SpecifyKind(now.Date, DateTimeKind.Utc);
            var newStudiedToday = await _repo.CountNewStudiedTodayByDeckAsync(userId, deckId, todayUtcStart, ct);
            var newRemaining = Math.Max(0, limit - newStudiedToday);

            if (newRemaining > 0)
            {
                var unseenWords = await _wordRepo.GetUnstudiedByDeckAsync(deckId, userId, newRemaining * 2, ct);
                var shuffled = WeightedShuffle(unseenWords, newRemaining);
                result.AddRange(shuffled.Select(w => w.WordToDueItem()));
            }

            return result;
        }

        /// <summary>
        /// Weighted random shuffle for review cards using a dynamic priority score.
        /// Score = Word.Weight × overdueScore × difficultyScore
        /// - overdueScore: logarithmic growth based on how overdue the card is (capped at 7 days)
        /// - difficultyScore: inverse of EaseFactor so harder cards surface more often
        /// </summary>
        private static List<StudyRecord> PriorityWeightedShuffle(List<StudyRecord> records, DateTime nowUtc)
        {
            var rng = Random.Shared;
            var pool = records.Select(r => (Record: r, Score: ComputePriorityScore(r, nowUtc))).ToList();
            var result = new List<StudyRecord>(records.Count);

            while (pool.Count > 0)
            {
                var totalScore = pool.Sum(x => x.Score);
                var roll = rng.NextDouble() * totalScore;
                double cum = 0;

                for (int i = 0; i < pool.Count; i++)
                {
                    cum += pool[i].Score;
                    if (roll <= cum)
                    {
                        result.Add(pool[i].Record);
                        pool.RemoveAt(i);
                        break;
                    }
                }
            }

            return result;
        }

        private static double ComputePriorityScore(StudyRecord record, DateTime nowUtc)
        {
            // Overdue factor: logarithmic scale, capped at 7 days to prevent extreme dominance
            var overdueHours = Math.Max(0, (nowUtc - record.NextReviewDate).TotalHours);
            var overdueScore = 1.0 + Math.Log(1 + Math.Min(overdueHours, 7 * 24));

            // Difficulty factor: lower EaseFactor → harder card → higher priority
            // Normalized so EF=2.5 (easy baseline) → 1.0, EF=1.3 (hardest) → ~1.92
            var difficultyScore = 2.5 / Math.Max(1.3, record.EaseFactor);

            return record.Word.Weight * overdueScore * difficultyScore;
        }

        private static List<Word> WeightedShuffle(List<Word> words, int take)
        {
            var rng = Random.Shared;
            var pool = words.ToList();
            var result = new List<Word>();

            while (result.Count < take && pool.Count > 0)
            {
                var totalWeight = pool.Sum(w => (double)w.Weight);
                var roll = rng.NextDouble() * totalWeight;
                double cum = 0;

                for (int i = 0; i < pool.Count; i++)
                {
                    cum += pool[i].Weight;
                    if (roll <= cum)
                    {
                        result.Add(pool[i]);
                        pool.RemoveAt(i);
                        break;
                    }
                }
            }

            return result;
        }
    }
}
