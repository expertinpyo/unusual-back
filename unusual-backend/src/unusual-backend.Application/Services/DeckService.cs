using unusual_backend.Application.DTOs;
using unusual_backend.Application.Mapper;
using unusual_backend.Application.Services.IServices;
using unusual_backend.Domain.Entities;
using unusual_backend.Domain.Repositories;

namespace unusual_backend.Application.Services
{
    public class DeckService : IDeckService
    {
        private readonly IDeckRepository _repo;
        private readonly IUserRepository _userRepo;
        private readonly IStudyRecordRepository _studyRecordRepo;
        private readonly IWordRepository _wordRepo;

        public DeckService(IDeckRepository repo, IUserRepository userRepo,
            IStudyRecordRepository studyRecordRepo, IWordRepository wordRepo)
        {
            _repo = repo;
            _userRepo = userRepo;
            _studyRecordRepo = studyRecordRepo;
            _wordRepo = wordRepo;
        }

        public async Task<List<DeckDTOs.DetailResponse>> GetDecksByAuthorAsync(Guid userId, CancellationToken ct)
        {
            var decks = await _repo.GetByAuthorAsync(userId, ct);
            return decks.Select(d => d.ToDetailRep()).ToList();
        }

        public async Task<DeckDTOs.DetailResponse> GetByIdAsync(Guid deckId, CancellationToken ct)
        {
            var deck = await _repo.GetByIdAsync(deckId, ct);
            if (deck is null) return null;
            return deck.ToDetailRep();
        }

        public async Task<Guid> AddAsync(Guid userId, DeckDTOs.CreateRequest req, CancellationToken ct)
        {
            var entity = new Deck(
                authorId: userId,
                title: req.Title,
                description: req.Description,
                langCode: req.LangCode,
                isPublic: req.IsPublic,
                dailyStudyLimit: req.DailyStudyLimit
            );

            await _repo.AddAsync(entity, ct);
            return entity.Id;
        }

        public async Task<bool> UpdateAsync(Guid deckId, DeckDTOs.UpdateRequest req, CancellationToken ct)
        {
            var entity = await _repo.GetByIdAsync(deckId, ct);
            if (entity is null) return false;

            entity.Update(req.Title, req.Description, req.LangCode, req.IsPublic, req.DailyStudyLimit);
            await _repo.UpdateAsync(entity, ct);

            return true;
        }

        public async Task<bool> DeleteAsync(Guid deckId, CancellationToken ct)
        {
            var entity = await _repo.GetByIdAsync(deckId, ct);
            if (entity is null) return false;

            await _repo.DeleteAsync(entity, ct);
            return true;
        }

        public async Task<List<DeckDTOs.StudyProgress>> GetStudyProgressAsync(Guid userId, CancellationToken ct)
        {
            var decks = await _repo.GetByAuthorAsync(userId, ct);

            var todayUtcStart = DateTime.UtcNow.Date;
            var result = new List<DeckDTOs.StudyProgress>();
            foreach (var deck in decks)
            {
                var totalWords = await _wordRepo.CountByDeckAsync(deck.Id, ct);
                var studiedWords = await _studyRecordRepo.CountStudiedByDeckAsync(userId, deck.Id, ct);
                var dueWords = await _studyRecordRepo.CountDueByDeckAsync(userId, deck.Id, DateTime.UtcNow, ct);
                var newStudiedToday = await _studyRecordRepo.CountNewStudiedTodayByDeckAsync(userId, deck.Id, todayUtcStart, ct);
                var reviewsDoneToday = await _studyRecordRepo.CountReviewsDoneTodayByDeckAsync(userId, deck.Id, todayUtcStart, ct);

                var status = studiedWords == 0 ? "not_started"
                    : studiedWords >= totalWords ? "completed"
                    : "in_progress";

                result.Add(new DeckDTOs.StudyProgress
                {
                    DeckId = deck.Id,
                    TotalWords = totalWords,
                    StudiedWords = studiedWords,
                    DueWords = dueWords,
                    NewStudiedToday = newStudiedToday,
                    ReviewsDoneToday = reviewsDoneToday,
                    DailyStudyLimit = deck.DailyStudyLimit,
                    Status = status
                });
            }

            return result;
        }
    }
}
