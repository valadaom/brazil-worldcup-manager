using System.Text.Json;
using System.Text.Json.Serialization;

namespace FootballTeamManager.ApiTests.Support;

internal static class ApiTestJson
{
    internal static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };
}
