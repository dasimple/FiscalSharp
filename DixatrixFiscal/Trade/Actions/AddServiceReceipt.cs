using Dixatrix.Fiscal.Symbols;
using Dixatrix.Fiscal.Trade.Symbols;
using System;
using System.Text.Json.Serialization;

namespace Dixatrix.Fiscal.Trade.Actions
{
    public static class AddServiceReceipt
    {
        public sealed class Params
        {
            [JsonPropertyName("token")]
            public string Token { get; set; }

            [JsonPropertyName("type")]
            public string Type { get; set; }

            [JsonPropertyName("total")]
            public decimal Total { get; set; }

            [JsonPropertyName("comment")]
            public string Comment { get; set; }
        }

        public sealed class Result
        {
            [JsonPropertyName("id")]
            public int DocumentId { get; set; }

            [JsonPropertyName("receipt")]
            public int ReceiptNumber { get; set; }

            [JsonPropertyName("report")]
            public int ZReportNumber { get; set; }

            [JsonPropertyName("datetime")]
            public DateTime DateTime { get; set; }

            [JsonPropertyName("validate")]
            public string Validated { get; set; }

            [JsonPropertyName("guid")]
            public string Id { get; set; }

            [JsonPropertyName("equipment")]
            public EquipmentEntry Equipment { get; set; }

            [JsonPropertyName("datamev")]
            public MevDataEntry MevData { get; set; }
        }
    }
}
