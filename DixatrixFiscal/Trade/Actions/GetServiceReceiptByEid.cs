using DaSimple.FiscalTrade.Symbols;
using System;
using System.Text.Json.Serialization;

namespace DaSimple.FiscalTrade.Actions
{
    public static class GetServiceReceiptByEid
    {
        public sealed class Params
        {
            [JsonPropertyName("eguid")]
            public string Id { get; set; }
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
