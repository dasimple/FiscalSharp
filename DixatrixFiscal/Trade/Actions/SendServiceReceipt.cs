using System.Text.Json.Serialization;

namespace Dixatrix.Fiscal.Trade.Actions
{
    public static class SendServiceReceipt
    {
        public sealed class Params
        {
            [JsonPropertyName("guid")]
            public string Id { get; set; }

            [JsonPropertyName("type")]
            public string Type { get; set; }

            [JsonPropertyName("recipient")]
            public string Recipient { get; set; }
        }
    }
}
