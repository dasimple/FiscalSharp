using System.Text.Json.Serialization;

namespace Dixatrix.Fiscal.Trade.Actions
{
    public static class PrintReport
    {
        public const string Action = "printReport";

        public sealed class Params
        {
            [JsonPropertyName("token")]
            public string Token { get; set; }

            [JsonPropertyName("guid")]
            public string Id { get; set; }

            [JsonPropertyName("type")]
            public string Type { get; set; }
        }

        public sealed class Result
        {
            [JsonPropertyName("filebase64")]
            public string FileContent { get; set; }
        }
    }
}
