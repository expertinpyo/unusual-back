namespace unusual_backend.Application.DTOs
{
    public static class LanguageDTOs
    {
        public sealed class Item
        {
            public string Code { get; init; } = "";
            public string Name { get; init; } = "";
            public string FlagCode { get; init; } = "";
        }
    }
}
