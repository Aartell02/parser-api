using Parser.Domain.Exceptions;
using Parser.Domain.Objects;

namespace Parser.API.Middleware
{
    public class DomainExceptionMiddleware(RequestDelegate next)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await next(context);
            }
            catch (DomainException ex)
            {
                context.Response.StatusCode = 400;
                
                var response = new ParseResponse(Domain.Enums.PayloadStatus.FAILED, 0, new List<IReadOnlyDictionary<string, string?>>());

                response.ErrorMessage = ex.Message;

                await context.Response.WriteAsJsonAsync(response);
            }
        }
    }
}
