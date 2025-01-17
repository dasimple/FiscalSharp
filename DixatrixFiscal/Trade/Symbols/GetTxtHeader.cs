using System.Text.Json.Serialization;

namespace DaSimple.FiscalTrade.Symbols
{
    public class GetTxtHeader
    {
        [JsonPropertyName("NameOfOrganizations")]
        public string NameOfOrganizations { get; set; }

        [JsonPropertyName("IDNOOfOrganizations")]
        public string IDNOOfOrganizations { get; set; }

        [JsonPropertyName("AdressOfOrganizations")]
        public string AdressOfOrganizations { get; set; }

        [JsonPropertyName("RegistrationNumber")]
        public string RegistrationNumber { get; set; }
    }
}
