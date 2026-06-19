using System.Text.Json;
using System.Text.Json.Serialization;

namespace Ytg.Framework.Http;

public class YtgJsonSerializerOptions
{
    private static readonly JsonSerializerOptions _jsonSerializerOptions;

    static YtgJsonSerializerOptions()
    {
        _jsonSerializerOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            DictionaryKeyPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true
        };
    }

    public static JsonSerializerOptions Default => _jsonSerializerOptions;
}
