using MediatR;
using Parser.Application.Commands;
using Parser.Application.Dtos;
using Parser.Domain.Aggregates;

namespace Parser.Application.Handlers
{
    public class PayloadParseHandler : IRequestHandler<PayloadParseCommand, ParseResponseDto>
    {
        public async Task<ParseResponseDto> Handle(PayloadParseCommand command, CancellationToken cancellationToken)
        {
            var payload = Payload.Create(command.Type, command.Content);

            var parseResult = payload.Parse();

            return await Task.FromResult(new ParseResponseDto(parseResult.Status, parseResult.RowsAffected, parseResult.Content));
        }
    }
}
