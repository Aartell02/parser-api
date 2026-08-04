namespace Parser.Domain.Exceptions
{
    public sealed class PayloadInvalidTypeException : DomainException
    {
        public PayloadInvalidTypeException(string type) : base($"Invalid type: '{type}'") { }
    }
}
