using DaSimple.FiscalTrade.Symbols;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Dixatrix.Fiscal.Actions
{
    public static class AuthenticateUser
    {
        public sealed class Params
        {
            [JsonPropertyName("clientid")]
            public string ClientId { get; set; }

            [JsonPropertyName("username")]
            public string Username { get; set; }

            [JsonPropertyName("password")]
            public string Password { get; set; }

            [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
            [JsonPropertyName("otherinfo")]
            public string OtherInfo { get; set; }
        }

        public sealed class Result
        {
            [JsonPropertyName("access")]
            public Dictionary<string, bool> Permissions { get; set; }

            [JsonPropertyName("equipment")]
            public EquipmentEntry Equipment { get; set; }

            [JsonPropertyName("expires")]
            public DateTime ExpiresDateTime { get; set; }

            [JsonPropertyName("terminal")]
            public PaymentTerminalEntryWithFlag Terminal { get; set; }

            [JsonPropertyName("token")]
            public string Token { get; set; }

            [JsonPropertyName("uiduser")]
            public string UserId { get; set; }

            [JsonPropertyName("user")]
            public string Username { get; set; }
        }
    }
}
