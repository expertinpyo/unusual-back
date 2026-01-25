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

        public DeckService(IDeckRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<DeckDTOs.DetailResponse>> GetDecksByAuthorAsync(Guid authorId, CancellationToken ct)
        {
            var decks = await _repo.GetByAuthorAsync(authorId, ct);
            return decks.Select(d => d.ToDetailRep()).ToList();
        }

        public async Task<DeckDTOs.DetailResponse> GetByIdAsync(Guid deckId, CancellationToken ct)
        {
            var deck = await _repo.GetByIdAsync(deckId, ct);
            if (deck is null) return null;
            return deck.ToDetailRep();
        }

        public async Task<Guid> AddAsync(DeckDTOs.CreateRequest req, CancellationToken ct)
        {
            var entity = new Deck(
                authorId: req.AuthorId,
                title: req.Title,
                description: req.Description,
                langCode: req.LangCode,
                isPublic: req.IsPublic
            );

            await _repo.AddAsync(entity, ct);
            return entity.Id;
        }

        public async Task<bool> UpdateAsync(Guid deckId, DeckDTOs.UpdateRequest req, CancellationToken ct)
        {
            var entity = await _repo.GetByIdAsync(deckId, ct);
            if (entity is null) return false;

            entity.Update(req.Title, req.Description, req.LangCode, req.IsPublic);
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
    }
}
