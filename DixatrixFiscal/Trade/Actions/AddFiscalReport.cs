using DaSimple.FiscalTrade.Symbols;
using System;
using System.Text.Json.Serialization;

namespace DaSimple.FiscalTrade.Actions
{
    public static class AddFiscalReport
    {
        public sealed class Params
        {
            [JsonPropertyName("type")]
            public string Type { get; set; }

            [JsonPropertyName("beginvalue")]
            public string From { get; set; }

            [JsonPropertyName("endvalue")]
            public string To { get; set; }

            [JsonPropertyName("comment")]
            public string Comment { get; set; }
        }

        public sealed class Result
        {
            [JsonPropertyName("id")]
            public string DocumentId { get; set; }

            [JsonPropertyName("datetime")]
            public DateTime DateTime { get; set; }

            [JsonPropertyName("validate")]
            public string Validated { get; set; }

            [JsonPropertyName("guid")]
            public string Id { get; set; }

            [JsonPropertyName("equipment")]
            public EquipmentEntry Equipment { get; set; }
        }
    }
}
