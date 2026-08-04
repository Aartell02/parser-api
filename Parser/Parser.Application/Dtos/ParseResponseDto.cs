using Parser.Domain.Enums;

namespace Parser.Application.Dtos
{
    public record ParseResponseDto(
        PayloadStatus Status,
        int RowsAffected,
        IReadOnlyList<IReadOnlyDictionary<string, string?>> Content);
}
