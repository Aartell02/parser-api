using MediatR;
using Parser.Domain.Objects;

namespace Parser.Application.Commands
{
    public record PayloadParseCommand(string Type, string Content) : IRequest<ParseResponse>;
}
