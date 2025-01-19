using Dixatrix.Fiscal.Trade.Symbols;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Dixatrix.Fiscal.Trade.Actions
{
    public static class GetServiceReceipts
    {
        public sealed class Result
        {
            [JsonPropertyName("list")]
            public List<object> ServiceReceipts { get; set; }
        }
    }
}
