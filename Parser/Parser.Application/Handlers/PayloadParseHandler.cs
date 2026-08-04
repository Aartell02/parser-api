using MediatR;
using Parser.Application.Commands;
using Parser.Domain.Aggregates;
using Parser.Domain.Objects;

namespace Parser.Application.Handlers
{
    public class PayloadParseHandler : IRequestHandler<PayloadParseCommand, ParseResponse>
    {
        public async Task<ParseResponse> Handle(PayloadParseCommand command, CancellationToken cancellationToken)
        {
            var payload = Payload.Create(command.Type, command.Content);

            var parseResult = payload.Parse();

            return await Task.FromResult(new ParseResponse(parseResult.Status, parseResult.RowsAffected, parseResult.Content));
        }
    }
}
