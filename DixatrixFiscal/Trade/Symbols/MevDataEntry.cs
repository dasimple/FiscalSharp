using System;
using System.Text.Json.Serialization;

namespace DaSimple.FiscalTrade.Symbols
{
    public class MevDataEntry
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("datetime")]
        public DateTime DateTime { get; set; }
    }
}
