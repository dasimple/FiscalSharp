using System.Text.Json.Serialization;

namespace DaSimple.FiscalTrade.Symbols
{
    public class EquipmentEntry
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("number")]
        public string Number { get; set; }

        [JsonPropertyName("address")]
        public string Address { get; set; }
    }
}
