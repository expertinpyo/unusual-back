namespace unusual_backend.Domain.Entities
{
    public class Language
    {
        public string Code { get; private set; } = string.Empty;
        public string Name { get; private set; } = string.Empty;
        public string FlagCode { get; private set; } = string.Empty;

        protected Language() { }

        public Language(string code, string name, string flagCode)
        {
            Code = code;
            Name = name;
            FlagCode = flagCode;
        }
    }
}
