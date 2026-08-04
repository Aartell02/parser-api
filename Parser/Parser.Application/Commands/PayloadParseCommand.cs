using MediatR;
using Parser.Application.Dtos;

namespace Parser.Application.Commands
{
    public record PayloadParseCommand(string Type, string Content) : IRequest<ParseResponseDto>;
}
