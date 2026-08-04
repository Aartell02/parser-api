using Parser.Domain.Enums;

namespace Parser.Domain.Objects
{
    public sealed class ParseResponse
    {
        public PayloadStatus Status { get; }
        public int RowsAffected { get; }
        public IReadOnlyList<IReadOnlyDictionary<string, string?>> Content { get; }

        public ParseResponse(PayloadStatus status, int rowsAffected, IReadOnlyList<IReadOnlyDictionary<string, string?>> content)
        {
            Status = status;
            RowsAffected = rowsAffected;
            Content = content;
        }
    }
}
