using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Dixatrix.Fiscal.Trade.Symbols
{
    public class ServiceReceiptText
    {
        [JsonPropertyName("Header")]
        public HeaderText Header { get; set; }

        [JsonPropertyName("Table")]
        public List<ReceiptTableItemText> Table { get; set; }

        [JsonPropertyName("RatesVAT")]
        public List<SumPairText> RatesVAT { get; set; }

        //[JsonPropertyName("AllowancesDiscounts")]
        //public List<Dictionary<string, string>> AllowancesDiscounts { get; set; }

        [JsonPropertyName("Total")]
        public List<SumPairText> Total { get; set; }

        [JsonPropertyName("Other")]
        public List<LineText> Other { get; set; }

        /*[JsonPropertyName("Barcode")]
        public string Barcode { get; set; }*/

        [JsonPropertyName("Footer")]
        public List<LineText> Footer { get; set; }

        [JsonPropertyName("DataBon")]
        public ReceiptDataText Data { get; set; }
    }
}
