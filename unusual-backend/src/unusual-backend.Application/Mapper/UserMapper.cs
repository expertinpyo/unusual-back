using unusual_backend.Application.DTOs;
using unusual_backend.Domain.Entities;

namespace unusual_backend.Application.Mapper
{
    public static class UserMapper
    {
        public static UserDTOs.Detail ToDetail(this User u) => new()
        {
            Id = u.Id,
            Email = u.Email,
            TargetLanguage = u.TargetLanguage,
            CreatedAt = u.CreatedAt
        };
    }
}
