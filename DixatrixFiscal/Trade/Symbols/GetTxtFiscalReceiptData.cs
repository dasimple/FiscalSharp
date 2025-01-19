using System.Text.Json.Serialization;

namespace Dixatrix.Fiscal.Trade.Symbols
{
    public class GetTxtFiscalReceiptData
    {
        [JsonPropertyName("Date")]
        public string Date { get; set; }

        [JsonPropertyName("Time")]
        public string Time { get; set; }

        [JsonPropertyName("Id")]
        public string Id { get; set; }

        [JsonPropertyName("Number")]
        public string Number { get; set; }

        [JsonPropertyName("NumberZ")]
        public string NumberZ { get; set; }

        [JsonPropertyName("FactoryNumber")]
        public string FactoryNumber { get; set; }

        [JsonPropertyName("CodeOperator")]
        public string CodeOperator { get; set; }

        [JsonPropertyName("RegistrationNumber")]
        public string RegistrationNumber { get; set; }

        [JsonPropertyName("QRCode")]
        public string QRCode { get; set; }

        [JsonPropertyName("ID_MEV")]
        public string MevId { get; set; }

        [JsonPropertyName("Date_MEV")]
        public string MevDate { get; set; }
    }
}
