using Dixatrix.Fiscal.Trade.Symbols;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Dixatrix.Fiscal.Trade.Actions
{
    public static class GetReportContent
    {
        public const string Action = "gettxtReport";

        public sealed class Params
        {
            [JsonPropertyName("token")]
            public string Token { get; set; }

            [JsonPropertyName("guid")]
            public string Id { get; set; }
        }

        public sealed class Result
        {
            [JsonPropertyName("Header")]
            public GetTxtHeader Header { get; set; }

            [JsonPropertyName("Title")]
            public List<GetTxtTextItem> Title { get; set; }

            [JsonPropertyName("Table")]
            public List<GetTxtTextSumPair> Table { get; set; }

            [JsonPropertyName("Other")]
            public List<GetTxtTextItem> Other { get; set; }

            [JsonPropertyName("DataBon")]
            public GetTxtReportData Data { get; set; }
        }
    }
}
