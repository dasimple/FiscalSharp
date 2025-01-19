using System.Text.Json.Serialization;

namespace Dixatrix.Fiscal.Trade.Symbols
{
    public class PaymentTerminalEntry
    {
        [JsonPropertyName("allowexternal")]
        public bool IsExternalAllowed { get; set; }

        [JsonPropertyName("address")]
        public string Address { get; set; }

        [JsonPropertyName("image")]
        public string Image { get; set; }

        [JsonPropertyName("linkimage")]
        public string ImageUrl { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("number")]
        public string Number { get; set; }

        [JsonPropertyName("provider")]
        public string Provider { get; set; }

        // TODO: Below can be changed with different providers, for future
        [JsonPropertyName("uid")]
        public string Uid { get; set; }

        [JsonPropertyName("devicesetupmode")]
        public int DeviceSetupMode { get; set; }
    }

    public class PaymentTerminalEntryWithFlag : PaymentTerminalEntry
    {
        [JsonPropertyName("isterminal")]
        public bool HasTerminal { get; set; }
    }
}
