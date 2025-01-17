using System.Text.Json.Serialization;

namespace DaSimple.FiscalTrade.Symbols
{
    public class GetTxtTextSumPair : GetTxtTextItem
    {
        [JsonPropertyName("Summ")]
        public string Sum { get; set; }
    }
}
