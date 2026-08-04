using Microsoft.AspNetCore.Mvc.Testing;
using Parser.API;
using Parser.Domain.Objects;
using System.Net;
using System.Net.Http.Json;
using System.Text;

namespace Parser.Tests
{
    public class ParserTests
    {
        public class ParserEndpointTests : IClassFixture<WebApplicationFactory<Program>>
        {
            private readonly HttpClient _client;

            public ParserEndpointTests(WebApplicationFactory<Program> factory)
            {
                _client = factory.CreateClient();
            }

            [Fact]
            public async Task Parse_ValidCsv_Returns200WithParsedRows()
            {
                var content = Convert.ToBase64String(Encoding.UTF8.GetBytes("a,b\n1,2"));

                var response = await _client.PostAsJsonAsync("/api/v1/parse-content", new { type = "CSV", content });

                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
                var body = await response.Content.ReadFromJsonAsync<ParseResponse>();
                Assert.Equal(1, body!.RowsAffected);
            }

            [Fact]
            public async Task Parse_InvalidType_Returns400WithErrorBody()
            {
                var response = await _client.PostAsJsonAsync("/api/v1/parse-content", new { type = "XML", content = "InvalidContent - Shouldn't even get to this one." });

                Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

                var body = await response.Content.ReadFromJsonAsync<Dictionary<string, string>>();
                Assert.Equal("Invalid type: 'XML'", body!["error"]);
            }

            [Fact]
            public async Task Parse_InvalidBase64Content_Returns400WithErrorBody()
            {
                var response = await _client.PostAsJsonAsync("/api/v1/parse-content", new { type = "CSV", content = "InvalidBase64" });
                Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

                var body = await response.Content.ReadFromJsonAsync<Dictionary<string, string>>();
                Assert.Equal("Content is not a valid Base64 string.", body!["error"]);
            }
        }
    }
}
