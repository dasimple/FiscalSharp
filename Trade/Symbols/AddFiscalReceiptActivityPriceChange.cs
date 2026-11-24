using System.Text.Json.Serialization;

namespace Dixatrix.Fiscal.Trade.Symbols
{
    public class AddFiscalReceiptActivityPriceChange
    {
        [JsonPropertyName("type")]
        public string Type { get; set; }

        [JsonPropertyName("percent")]
        public decimal Percent { get; set; }

        [JsonPropertyName("rate")]
        public decimal Rate { get; set; }
    }
}
