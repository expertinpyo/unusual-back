using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace unusual_backend.Application.DTOs
{
    public static class UserDTOs
    {
        public sealed class Detail
        {
            public Guid Id { get; init; }
            public string Email { get; init; } = "";
            public string TargetLanguage { get; init; } = "en";
            public DateTime CreatedAt { get; init; }
        }

        public sealed class CreateRequest
        {
            public string Email { get; init; } = "";
            public string Password { get; init; } = "";
            public string TargetLanguage { get; init; } = "en";
        }

        public sealed class UpdateRequest
        {
            public string Email { get; init; } = "";
            public string TargetLanguage { get; init; } = "en";
        }

        public sealed class LoginRequest
        {
            public string Email { get; init; } = "";
            public string Password { get; init; } = "";
        }

        public sealed class LoginResponse
        {
            public Guid UserId { get; init; }
            public string AccessToken { get; init; } = "";
        }
    }
}
