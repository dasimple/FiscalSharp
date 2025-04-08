using System.Text.Json.Serialization;

namespace Dixatrix.Fiscal.Trade.Symbols
{
    public class SumPairText : LineText
    {
        [JsonPropertyName("Summ")]
        public string Sum { get; set; }
    }
}
