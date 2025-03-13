using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Dixatrix.Fiscal.Trade.Symbols
{
    public class ReportText
    {
        [JsonPropertyName("Header")]
        public HeaderText Header { get; set; }

        [JsonPropertyName("Title")]
        public List<LineText> Title { get; set; }

        [JsonPropertyName("Table")]
        public List<SumPairText> Table { get; set; }

        [JsonPropertyName("Other")]
        public List<LineText> Other { get; set; }

        [JsonPropertyName("DataBon")]
        public ReportDataText Data { get; set; }
    }
}
