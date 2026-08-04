using MediatR;
using Microsoft.AspNetCore.Mvc;
using Parser.Application.Commands;
using Parser.Application.Dtos;

namespace Parser.API.Controllers
{
    [ApiController]
    [Route("api/v1/parse-content")]
    public class ParserController(IMediator mediator) : ControllerBase
    {
        [HttpPost]
        [ProducesResponseType(typeof(ParseResponseDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> Parse([FromBody] PayloadParseCommand request)
        {
            var response = await mediator.Send(request);
            return Ok(response);
        }
    }
}
