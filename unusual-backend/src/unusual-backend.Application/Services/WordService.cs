using unusual_backend.Application.DTOs;
using unusual_backend.Application.Mapper;
using unusual_backend.Application.Services.IServices;
using unusual_backend.Domain.Entities;
using unusual_backend.Domain.Repositories;

namespace unusual_backend.Application.Services
{
    public class WordService : IWordService
    {
        private readonly IWordRepository _repo;

        public WordService(IWordRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<WordDTOs.DetailResponse>> GetWordsByDeckAsync(Guid deckId, CancellationToken ct)
        {
            var words = await _repo.GetByDeckAsync(deckId, ct);
            return words.Select(w => w.ToDetailRep()).ToList();
        }

        public async Task<WordDTOs.PagedResponse> GetWordsByDeckPagedAsync(
            Guid deckId, int offset, int limit, string sortBy, bool ascending, CancellationToken ct)
        {
            var (items, totalCount) = await _repo.GetByDeckPagedAsync(deckId, offset, limit, sortBy, ascending, ct);
            return new WordDTOs.PagedResponse
            {
                Items = items.Select(w => w.ToDetailRep()).ToList(),
                TotalCount = totalCount,
                Offset = offset,
                Limit = limit
            };
        }

        public async Task<WordDTOs.DetailResponse?> GetByIdAsync(Guid id, CancellationToken ct)
        {
            var word = await _repo.GetByIdAsync(id, ct);
            if (word is null) return null;
            return word.ToDetailRep();
        }

        public async Task<Guid> AddAsync(WordDTOs.CreateRequest req, CancellationToken ct)
        {
            var entity = new Word(
                deckId: req.DeckId,
                frontText: req.FrontText,
                backText: req.BackText,
                hintText: req.HintText,
                frontExample: req.FrontExample,
                backExample: req.BackExample,
                weight: req.Weight
            );

            await _repo.AddAsync(entity, ct);
            return entity.Id;
        }

        public async Task<List<Guid>> BulkAddAsync(List<WordDTOs.CreateRequest> words, CancellationToken ct)
        {
            var entities = words.Select(req => new Word(
                deckId: req.DeckId,
                frontText: req.FrontText,
                backText: req.BackText,
                hintText: req.HintText,
                frontExample: req.FrontExample,
                backExample: req.BackExample,
                weight: req.Weight
            )).ToList();

            await _repo.BulkAddAsync(entities, ct);
            return entities.Select(e => e.Id).ToList();
        }

        public async Task<bool> UpdateAsync(Guid wordId, WordDTOs.UpdateRequest req, CancellationToken ct)
        {
            var entity = await _repo.GetByIdAsync(wordId, ct);
            if (entity is null) return false;

            entity.Update(req.FrontText, req.BackText, req.HintText, req.FrontExample, req.BackExample, req.Weight);
            await _repo.UpdateAsync(entity, ct);

            return true;
        }

        public async Task<bool> DeleteAsync(Guid wordId, CancellationToken ct)
        {
            var entity = await _repo.GetByIdAsync(wordId, ct);
            if (entity is null) return false;

            await _repo.DeleteAsync(entity, ct);
            return true;
        }
    }
}
