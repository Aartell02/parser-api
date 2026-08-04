using Parser.Domain.Enums;

namespace Parser.Domain.Objects
{
    public sealed class ParseResponse
    {
        public PayloadStatus Status { get; }
        public int Rows{ get; }
        public IReadOnlyList<IReadOnlyDictionary<string, string?>> Content { get; }
        public string? ErrorMessage {get; set; }

        public ParseResponse(PayloadStatus status, int rows, IReadOnlyList<IReadOnlyDictionary<string, string?>> content)
        {
            Status = status;
            Rows = rows;
            Content = content;
        }
    }
}
