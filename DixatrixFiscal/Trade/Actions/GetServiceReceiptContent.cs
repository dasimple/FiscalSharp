using Dixatrix.Fiscal.Trade.Symbols;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Dixatrix.Fiscal.Trade.Actions
{
    public static class GetServiceReceiptContent
    {
        public sealed class Params
        {

            [JsonPropertyName("guid")]
            public string Id { get; set; }
        }

        public sealed class Result
        {
            [JsonPropertyName("Header")]
            public GetTxtHeader Header { get; set; }

            [JsonPropertyName("Table")]
            public List<GetTxtFiscalReceiptTableItem> Table { get; set; }

            [JsonPropertyName("RatesVAT")]
            public List<GetTxtTextSumPair> RatesVAT { get; set; }

            //[JsonPropertyName("AllowancesDiscounts")]
            //public List<Dictionary<string, string>> AllowancesDiscounts { get; set; }

            [JsonPropertyName("Total")]
            public List<GetTxtTextSumPair> Total { get; set; }

            [JsonPropertyName("Other")]
            public List<GetTxtTextItem> Other { get; set; }

            /*[JsonPropertyName("Barcode")]
            public string Barcode { get; set; }*/

            [JsonPropertyName("Footer")]
            public List<GetTxtTextItem> Footer { get; set; }

            [JsonPropertyName("DataBon")]
            public GetTxtFiscalReceiptData Data { get; set; }
        }
    }
}
