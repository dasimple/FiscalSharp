using System.Text.Json.Serialization;

namespace Dixatrix.Fiscal.Trade.Symbols
{
    public class GetTxtTextItem
    {
        [JsonPropertyName("Text")]
        public string Text { get; set; }

        [JsonPropertyName("Obligatory")]
        public bool Required { get; set; }
    }
}
