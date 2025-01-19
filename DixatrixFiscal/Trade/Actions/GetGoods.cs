using Dixatrix.Fiscal.Trade.Symbols;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Dixatrix.Fiscal.Trade.Actions
{
    public static class GetGoods
    {
        public sealed class Params
        {
            [JsonPropertyName("withimage")]
            public bool WithImage { get; set; }
        }

        public sealed class Result
        {
            [JsonPropertyName("list")]
            public List<object> Goods { get; set; }
        }
    }
}
