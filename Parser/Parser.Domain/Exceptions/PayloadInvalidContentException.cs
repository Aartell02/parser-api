namespace Parser.Domain.Exceptions
{
    public sealed class PayloadInvalidContentException : DomainException
    {
        public PayloadInvalidContentException(string message) : base(message) { }
    }
}
