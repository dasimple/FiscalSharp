using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Dixatrix.Fiscal.Trade.Symbols
{
    public class AddFiscalReceipt
    {
        [JsonPropertyName("activities")]
        public List<AddFiscalReceiptActivity> Activities { get; set; }

        [JsonPropertyName("additionals")]
        public AddFiscalReceiptAdditional Additional { get; set; }

        [JsonPropertyName("comment")]
        public string Comment { get; set; }

        [JsonPropertyName("payments")]
        public Dictionary<string, decimal> Payments { get; set; }

        [JsonPropertyName("eguid")]
        public string ExternalId { get; set; }

        [JsonPropertyName("check")]
        public bool CheckUnique { get; set; }
    }
}
