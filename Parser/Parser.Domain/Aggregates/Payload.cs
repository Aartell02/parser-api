using Parser.Domain.Enums;
using Parser.Domain.Exceptions;
using Parser.Domain.Objects;
using System.Text;
using System.Text.Json;

namespace Parser.Domain.Aggregates
{
    public class Payload
    {
        public PayloadType Type { get; private init; }
        public string Content { get; private init; }

        Payload(PayloadType type, string content)
        {
            Type = type;
            Content = content;
        }

        public static Payload Create(string type, string content)
        {
            var payloadType = ParsePayloadType(type);

            var decodedContent = DecodeBase64(content);

            return new Payload(payloadType, decodedContent);

            static PayloadType ParsePayloadType(string type)
            {
                if (Enum.TryParse(type, ignoreCase: true, out PayloadType payloadType) && Enum.IsDefined(payloadType))
                    return payloadType;
                else
                    throw new PayloadInvalidTypeException(type);
            }

            static string DecodeBase64(string base64Content)
            {
                try
                {
                    byte[] decodedBytes = Convert.FromBase64String(base64Content);
                    return Encoding.UTF8.GetString(decodedBytes);
                }
                catch (FormatException)
                {
                    throw new PayloadInvalidContentException("Content is not a valid Base64 string.");
                }
            }
        }

        public ParseResponse Parse()
        {
            return Type switch
            {
                PayloadType.CSV => ParseCsv(),
                PayloadType.INTERNAL_JSON => ParseInternalJson(),
                _ => throw new PayloadUnsupportedTypeException(Type)
            };
        }

        private ParseResponse ParseCsv()
        {
            var lines = Content.Split('\n').Select(l => l.TrimEnd('\r')).Where(l => !string.IsNullOrWhiteSpace(l)).ToArray();

            if (lines.Length == 0) 
                throw new PayloadInvalidContentException("Content is empty.");

            var header = SplitLine(lines[0]);

            if (header.Any(string.IsNullOrWhiteSpace)) 
                throw new PayloadInvalidContentException("Header contains an empty column name.");

            var rows = new List<IReadOnlyDictionary<string, string?>>(lines.Length - 1);

            for (var i = 1; i < lines.Length; i++)
            {
                var values = SplitLine(lines[i]);

                if (values.Length != header.Length)
                    throw new PayloadInvalidContentException(
                        $"Row {i + 1} has {values.Length} values, expected {header.Length}.");

                Dictionary<string, string?> row = new(header.Length, StringComparer.OrdinalIgnoreCase);
                for (int column = 0; column < header.Length; column++)
                    row[header[column]] = string.IsNullOrEmpty(values[column]) ? null : values[column];

                rows.Add(row);
            }
            return new ParseResponse(PayloadStatus.PARSED, rows.Count, rows);

            string[] SplitLine(string line) => line.Split(',').Select(v => v.Trim()).ToArray();
        }

        private ParseResponse ParseInternalJson()
        {
            InternalJsonPayload? payload;

            try
            {
                payload = JsonSerializer.Deserialize<InternalJsonPayload>(Content, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    MaxDepth = 32
                });
            }
            catch (JsonException e)
            {
                throw new PayloadInvalidContentException($"Content is not valid JSON: {e.Message}");
            }

            if (payload?.Header is null)
                throw new PayloadInvalidContentException("Missing 'header' property.");

            int headerSize = payload.Header.Length;

            if (headerSize == 0 || payload.Header.Any(string.IsNullOrWhiteSpace))
                throw new PayloadInvalidContentException("Header contains an empty column name.");

            var body = payload.Body ?? [];
            var rows = new List<IReadOnlyDictionary<string, string?>>(body.Length);

            for (int i = 0; i < body.Length; i++)
            {
                if (body[i].Length != headerSize)
                    throw new PayloadInvalidContentException(
                        $"Row {i + 1} has {body[i].Length} values, expected {headerSize}.");

                var row = new Dictionary<string, string?>(headerSize, StringComparer.OrdinalIgnoreCase);
                for (int c = 0; c < headerSize; c++)
                {
                    var value = body[i][c];
                    row[payload.Header[c]] = value.ValueKind switch
                    {
                        JsonValueKind.Null => null,
                        JsonValueKind.String => value.GetString(),
                        JsonValueKind.Undefined => null,
                        _ => value.GetRawText()
                    };
                }

                rows.Add(row);
            }

            return new ParseResponse(PayloadStatus.PARSED, rows.Count, rows);
        }
        private sealed record InternalJsonPayload(string[]? Header, JsonElement[][]? Body);
    }
}
