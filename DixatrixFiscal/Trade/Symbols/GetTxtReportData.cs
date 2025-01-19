using System.Text.Json.Serialization;

namespace Dixatrix.Fiscal.Trade.Symbols
{
    public class GetTxtReportData
    {
        [JsonPropertyName("TextRaport")]
        public string Content { get; set; }

        [JsonPropertyName("Date")]
        public string Date { get; set; }

        [JsonPropertyName("Time")]
        public string Time { get; set; }

        [JsonPropertyName("Id")]
        public string Id { get; set; }

        [JsonPropertyName("NumberZ")]
        public string NumberZ { get; set; }

        [JsonPropertyName("FactoryNumber")]
        public string FactoryNumber { get; set; }

        [JsonPropertyName("CodeOperator")]
        public string CodeOperator { get; set; }

        [JsonPropertyName("RegistrationNumber")]
        public string RegistrationNumber { get; set; }

        [JsonPropertyName("ID_MEV")]
        public string MevId { get; set; }

        [JsonPropertyName("Date_MEV")]
        public string MevDate { get; set; }
    }
}
