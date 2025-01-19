using System.Text.Json.Serialization;

namespace Dixatrix.Fiscal.Trade.Symbols
{
    public class AddFiscalReceiptActivity
    {
        [JsonPropertyName("guid")]
        public string Id { get; set; }

        [JsonPropertyName("price")]
        public decimal Price { get; set; }

        [JsonPropertyName("amount")]
        public decimal Amount { get; set; }

        [JsonPropertyName("total")]
        public decimal Sum { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [JsonPropertyName("vat")]
        public string Vat { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [JsonPropertyName("content")]
        public string Description { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [JsonPropertyName("others")]
        public AddFiscalReceiptActivityPriceChange PriceChange { get; set; }
    }
}
