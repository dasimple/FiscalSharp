using System.Text.Json.Serialization;

namespace Dixatrix.Fiscal.Trade.Actions
{
    public static class PrintFiscalReport
    {
        public const string Action = "printFiscalReport";

        public sealed class Params
        {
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
