using System.Text.Json.Serialization;

namespace Dixatrix.Fiscal
{
    internal sealed class FiscalRequest<T>
    {
        [JsonPropertyName("url")]
        public string Action { get; set; }

        [JsonPropertyName("data_url")]
        public T Payload { get; set; }
    }
}
