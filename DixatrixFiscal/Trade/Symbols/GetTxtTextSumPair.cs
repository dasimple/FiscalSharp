using System.Text.Json.Serialization;

namespace Dixatrix.Fiscal.Trade.Symbols
{
    public class GetTxtTextSumPair : GetTxtTextItem
    {
        [JsonPropertyName("Summ")]
        public string Sum { get; set; }
    }
}
