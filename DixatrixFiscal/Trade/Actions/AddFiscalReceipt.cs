using Dixatrix.Fiscal.Symbols;
using Dixatrix.Fiscal.Trade.Symbols;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Dixatrix.Fiscal.Trade.Actions
{
    public static class AddFiscalReceipt
    {
        public sealed class Params
        {
            [JsonPropertyName("activities")]
            public List<AddFiscalReceiptActivity> Activities { get; set; }

            [JsonPropertyName("additionals")]
            public AddFiscalReceiptAdditional Additional { get; set; }

            [JsonPropertyName("comment")]
            public string Comment { get; set; }

            [JsonPropertyName("payments")]
            public AddFiscalReceiptPayments Payments { get; set; }

            [JsonPropertyName("eguid")]
            public string ExternalId { get; set; }

            [JsonPropertyName("check")]
            public bool CheckUnique { get; set; }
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

            [JsonPropertyName("mev")]
            public string MevUrl { get; set; }

            [JsonPropertyName("datamev")]
            public MevDataEntry MevData { get; set; }
        }
    }
}
