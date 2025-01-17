using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace DaSimple.FiscalTrade.Actions
{
    public static class GetFiscalReports
    {
        public sealed class Result
        {
            [JsonPropertyName("list")]
            public List<object> FiscalReports { get; set; }
        }
    }
}
