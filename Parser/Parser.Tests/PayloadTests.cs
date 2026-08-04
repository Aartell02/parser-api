using Parser.Domain.Aggregates;
using Parser.Domain.Exceptions;

namespace Parser.Tests
{
    public class PayloadTests
    {
        [Fact]
        public void Payload_ShouldDecodeContentOnCreate()
        {
            string originalContent = "Hello, World!";
            var encodedContent = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(originalContent));
            var payload = Payload.Create("CSV", encodedContent);

            Assert.Equal(originalContent, payload.Content);
        }

        [Fact]
        public void Payload_ShouldThrowExceptionForInvalidBase64Content()
        {
            string invalidBase64Content = "InvalidBase64String";
            Assert.Throws<PayloadInvalidContentException>(() =>
            {
                var payload = Payload.Create("CSV", invalidBase64Content);
            });
        }

        [Fact]
        public void Payload_ShouldThrowExceptionForInvalidType()
        {
            string validBase64Content = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes("Hello, World!"));
            Assert.Throws<PayloadInvalidTypeException>(() =>
            {
                var payload = Payload.Create("INVALID_TYPE", validBase64Content);
            });
        }


    }
}