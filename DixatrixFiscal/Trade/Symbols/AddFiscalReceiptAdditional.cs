using System.Text.Json.Serialization;

namespace Dixatrix.Fiscal.Trade.Symbols
{
    public class AddFiscalReceiptAdditional
    {
        [JsonPropertyName("email")]
        public string Email { get; set; }

        [JsonPropertyName("mobile")]
        public string PhoneNumber { get; set; }

        [JsonPropertyName("notes")]
        public string Notes { get; set; }
    }
}
