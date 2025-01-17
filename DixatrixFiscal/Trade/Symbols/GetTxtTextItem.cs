using System.Text.Json.Serialization;

namespace DaSimple.FiscalTrade.Symbols
{
    public class GetTxtTextItem
    {
        [JsonPropertyName("Text")]
        public string Text { get; set; }

        [JsonPropertyName("Obligatory")]
        public bool Required { get; set; }
    }
}
