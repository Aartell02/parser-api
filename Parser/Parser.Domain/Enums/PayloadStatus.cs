using System.Text.Json.Serialization;

namespace Parser.Domain.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum PayloadStatus
    {
        PARSED,
        FAILED
    }
}
