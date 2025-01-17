using System.Text.Json.Serialization;

namespace Dixatrix.Fiscal.Actions
{
    public static class SendDeviceInfo
    {
        public sealed class Params
        {
            [JsonPropertyName("clientid")]
            public string ClientId { get; set; }

            [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
            [JsonPropertyName("name")]
            public string Name { get; set; }

            [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
            [JsonPropertyName("model")]
            public string Model { get; set; }
        }
    }
}
