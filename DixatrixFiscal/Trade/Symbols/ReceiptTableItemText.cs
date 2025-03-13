using System.Text.Json.Serialization;

namespace Dixatrix.Fiscal.Trade.Symbols
{
    public class ReceiptTableItemText
    {
        [JsonPropertyName("Content")]
        public string Content { get; set; }

        [JsonPropertyName("Quantity")]
        public string Quantity { get; set; }

        [JsonPropertyName("Price")]
        public string Price { get; set; }

        [JsonPropertyName("RateVAT")]
        public string RateVAT { get; set; }

        [JsonPropertyName("Total")]
        public string Total { get; set; }

        [JsonPropertyName("Other")]
        public FiscalReceiptTableItemOtherText Other { get; set; }
    }
}
