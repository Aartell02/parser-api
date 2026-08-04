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
                var content = Convert.ToBase64String(Encoding.UTF8.GetBytes("col1,col2\n11,12"));

                var response = await _client.PostAsJsonAsync("/api/v1/parse-content", new { type = "CSV", content });

                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
                var body = await response.Content.ReadFromJsonAsync<ParseResponse>();
                Assert.Equal(1, body!.Rows);
            }

            [Fact]
            public async Task Parse_ValidInternalJson_Returns200WithParsedRows()
            {
                var jsonContent = """{"header":["col1","col2"],"body":[["11","12"],["21","22"]]}""";
                var content = Convert.ToBase64String(Encoding.UTF8.GetBytes(jsonContent));

                var response = await _client.PostAsJsonAsync("/api/v1/parse-content", new { type = "INTERNAL_JSON", content });

                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
                var body = await response.Content.ReadFromJsonAsync<ParseResponse>();
                Assert.Equal(2, body!.Rows);
                Assert.Equal("11", body.Content[0]["col1"]);
            }

            [Fact]
            public async Task Parse_InvalidType_Returns400WithErrorBody()
            {
                var response = await _client.PostAsJsonAsync("/api/v1/parse-content", new { type = "XML", content = "InvalidContent - Shouldn't even get to this one." });

                Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

                var body = await response.Content.ReadFromJsonAsync<ParseResponse>();
                Assert.Equal("Invalid type: 'XML'", body!.ErrorMessage);
            }

            [Fact]
            public async Task Parse_InvalidBase64Content_Returns400WithErrorBody()
            {
                var response = await _client.PostAsJsonAsync("/api/v1/parse-content", new { type = "CSV", content = "InvalidBase64" });
                Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

                var body = await response.Content.ReadFromJsonAsync<ParseResponse>();
                Assert.Equal("Content is not a valid Base64 string.", body!.ErrorMessage);
            }
        }
    }
}
