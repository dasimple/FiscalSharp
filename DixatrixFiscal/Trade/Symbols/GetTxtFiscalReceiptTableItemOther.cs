using System.Text.Json.Serialization;

namespace Dixatrix.Fiscal.Trade.Symbols
{
    public class GetTxtFiscalReceiptTableItemOther
    {
        [JsonPropertyName("Type")]
        public string Type { get; set; }

        [JsonPropertyName("Percent")]
        public string Percent { get; set; }

        [JsonPropertyName("Sum")]
        public string Sum { get; set; }
    }
}
