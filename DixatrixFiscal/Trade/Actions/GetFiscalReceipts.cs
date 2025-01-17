using DaSimple.FiscalTrade.Symbols;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace DaSimple.FiscalTrade.Actions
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
