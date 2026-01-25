using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using unusual_backend.Application.DTOs;
using unusual_backend.Domain.Entities;

namespace unusual_backend.Application.Mapper
{
    public static class DeckMapper
    {
        public static DeckDTOs.DetailResponse ToDetailRep(this Deck d) => new()
        {
            Id = d.Id,
            AuthorId = d.AuthorId,
            Title = d.Title,
            Description = d.Description,
            IsPublic = d.IsPublic,
            LangCode = d.LangCode,
            CreatedAt = d.CreatedAt,
            UpdatedAt = d.UpdatedAt
        };

        public static DeckDTOs.CreateResponse ToCreateRep(this Deck d) => new()
        {
            Id = d.Id
        };
    }
}
