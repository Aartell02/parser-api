using Parser.Domain.Enums;

namespace Parser.Domain.Exceptions
{
    public sealed class PayloadUnsupportedTypeException : DomainException
    {
        public PayloadUnsupportedTypeException(PayloadType type) : base($"Unsupported type: '{type}'") { }
    }
}
