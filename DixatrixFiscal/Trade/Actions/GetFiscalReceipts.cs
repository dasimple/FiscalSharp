using Dixatrix.Fiscal.Trade.Symbols;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Dixatrix.Fiscal.Trade.Actions
{
    public static class GetFiscalReceipts
    {
        public sealed class Result
        {
            [JsonPropertyName("list")]
            public List<object> FiscalReceipts { get; set; }
        }
    }
}
