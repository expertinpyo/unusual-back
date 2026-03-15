using unusual_backend.Application.DTOs;
using unusual_backend.Domain.Entities;

namespace unusual_backend.Application.Mapper
{
    public static class WordMapper
    {
        public static WordDTOs.DetailResponse ToDetailRep(this Word w) => new()
        {
            Id = w.Id,
            DeckId = w.DeckId,
            FrontText = w.FrontText,
            FrontExample = w.FrontExample,
            BackText = w.BackText,
            BackExample = w.BackExample,
            HintText = w.HintText,
            Weight = w.Weight,
            CreatedAt = w.CreatedAt,
            UpdatedAt = w.UpdatedAt
        };
    }
}
