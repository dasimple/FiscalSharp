

using System;
using System.Text.Json.Serialization;

namespace Dixatrix.Fiscal
{
    internal sealed class FiscalResponse<T>
    {
        [JsonPropertyName("return")]
        public string Code { get; set; }

        [JsonPropertyName("message")]
        public string Message { get; set; }

        [JsonPropertyName("data")]
        public T Data { get; set; }

        [JsonPropertyName("time")]
        public DateTime DateTime { get; set; }
    }
}
