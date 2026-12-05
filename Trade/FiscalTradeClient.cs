using Dixatrix.Fiscal.Trade.Symbols;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Dixatrix.Fiscal.Trade
{
    [ComVisible(true)]
    public sealed class FiscalTradeClient : FiscalClient
    {
        #region Constants
        public const string EmptyListError = "Lista este nula";
        public const string ReportNotCreatedError = "Is Not Find Report Z";
        public const string CustomIdNotFoundError = "Is not find eGUID";
        #endregion

        #region Goods

        public List<JsonElement> GetGoods(bool includeImages = false)
        {
            var payload = new JsonObject
            {
                { "withimage", includeImages }
            };
            return ExtractList("getlistofgoods", payload);
        }

        public string GetGoodsAsJson(bool includeImages = false)
        {
            return PrintAsJson(() => GetGoods(includeImages));
        }

        #endregion

        #region Fiscal receipts

        public JsonElement AddFiscalReceipt(JsonObject payload)
        {
            return CallWithToken("addFiscalReceipt", payload);
        }

        public JsonElement AddFiscalReceipt(AddFiscalReceipt payload)
        {
            return AddFiscalReceipt(JsonSerializer.SerializeToNode(payload).AsObject());
        }

        public string AddFiscalReceiptAsJson(string json)
        {
            var payload = JsonSerializer.Deserialize<JsonObject>(json);
            return PrintAsJson(() => AddFiscalReceipt(payload));
        }

        public List<JsonElement> GetFiscalReceipts()
        {
            return ExtractList("listFiscalReceipt");
        }

        public string GetFiscalReceiptsAsJson()
        {
            return PrintAsJson(() => GetFiscalReceipts());
        }

        public List<JsonElement> GetFiscalReceiptsBy(string type, string startValue, string endValue)
        {
            var payload = new JsonObject
            {
                { "type", type },
                { "beginvalue", startValue },
                { "endvalue", endValue }
            };
            return ExtractList("listbyperiodFiscalReceipt", payload);
        }

        public string GetFiscalReceiptsByAsJson(string type, string startValue, string endValue)
        {
            return PrintAsJson(() => GetFiscalReceiptsBy(type, startValue, endValue));
        }

        public JsonElement GetFiscalReceiptByCustomId(string id)
        {
            return GetItemByCustomId("requestbyeguidFiscalReceipt", id);
        }

        public string GetFiscalReceiptByCustomIdAsJson(string id)
        {
            return PrintAsJson(() => GetFiscalReceiptByCustomId(id));
        }

        public JsonElement GetFiscalReceiptContent(string guid)
        {
            return GetItemContent("gettxtFiscalReceipt", guid);
        }

        public string GetFiscalReceiptContentAsJson(string guid)
        {
            return PrintAsJson(() => GetFiscalReceiptContent(guid));
        }

        public string OutputFiscalReceipt(string guid, string type)
        {
            return OutputItem("printFiscalReceipt", guid, type);
        }

        public bool SendFiscalReceipt(string guid, string type, string recipient)
        {
            return SendItem("sendFiscalReceipt", guid, type, recipient);
        }

        #endregion

        #region Fiscal reports

        public JsonElement AddFiscalReport(string type, string startValue, string endValue, string comment = "")
        {
            var payload = new JsonObject
            {
                { "type", type },
                { "beginvalue", startValue },
                { "endvalue", endValue },
                { "comment", comment }
            };
            return CallWithToken("addFiscalReport", payload);
        }

        public string AddFiscalReportAsJson(string type, string startValue, string endValue, string comment = "")
        {
            return PrintAsJson(() => AddFiscalReport(type, startValue, endValue, comment));
        }

        public List<JsonElement> GetFiscalReports()
        {
            return ExtractList("listFiscalReport");
        }

        public string GetFiscalReportsAsJson()
        {
            return PrintAsJson(() => GetFiscalReports());
        }

        public string OutputFiscalReport(string guid, string type)
        {
            return OutputItem("printFiscalReport", guid, type);
        }

        public bool SendFiscalReport(string guid, string recipient)
        {
            return SendItem("sendFiscalReport", guid, "1", recipient);
        }

        #endregion

        #region Reports

        public JsonElement AddReport(string type, string notes = "", string comment = "")
        {
            var payload = new JsonObject
            {
                { "type", type },
                { "notes", notes },
                { "comment", comment }
            };
            return CallWithToken("addReport", payload);
        }

        public string AddReportAsJson(string type, string notes = "", string comment = "")
        {
            return PrintAsJson(() => AddReport(type, notes, comment));
        }

        public JsonElement AddXReport(string notes = "", string comment = "")
        {
            return AddReport("2", notes, comment);
        }

        public string AddXReportAsJson(string notes = "", string comment = "")
        {
            return PrintAsJson(() => AddXReport(notes, comment));
        }

        public JsonElement AddZReport(string notes = "", string comment = "")
        {
            return AddReport("1", notes, comment);
        }

        public string AddZReportAsJson(string notes = "", string comment = "")
        {
            return PrintAsJson(() => AddZReport(notes, comment));
        }

        public List<JsonElement> GetReports()
        {
            return ExtractList("listReport");
        }

        public string GetReportsAsJson()
        {
            return PrintAsJson(() => GetReports());
        }

        public List<JsonElement> GetReportsBy(string type, string startValue, string endValue)
        {
            var payload = new JsonObject
            {
                { "type", type },
                { "beginvalue", startValue },
                { "endvalue", endValue }
            };
            return ExtractList("listbyperiodReport", payload);
        }

        public string GetReportsByAsJson(string type, string startValue, string endValue)
        {
            return PrintAsJson(() => GetReportsBy(type, startValue, endValue));
        }

        public JsonElement GetReportByCustomId(string id)
        {
            return GetItemByCustomId("requestbyeguidReport", id);
        }

        public string GetReportByCustomIdAsJson(string id)
        {
            return PrintAsJson(() => GetReportByCustomId(id));
        }

        public JsonElement GetReportContent(string guid)
        {
            return GetItemContent("gettxtReport", guid);
        }

        public string GetReportContentAsJson(string guid)
        {
            return PrintAsJson(() => GetReportContent(guid));
        }

        public string OutputReport(string guid, string type)
        {
            return OutputItem("printReport", guid, type);
        }

        public bool SendReport(string guid, string recipient)
        {
            return SendItem("sendReport", guid, "1", recipient);
        }

        #endregion

        #region Service receipts

        public JsonElement AddServiceReceipt(string type, decimal total, string comment = "")
        {
            var payload = new JsonObject
            {
                { "type", type },
                { "total", total },
                { "comment", comment }
            };
            return CallWithToken("addServiceReceipt", payload);
        }

        public string AddServiceReceiptAsJson(string type, decimal total, string comment = "")
        {
            return PrintAsJson(() => AddServiceReceipt(type, total, comment));
        }

        public JsonElement AddPayInServiceReceipt(decimal total, string comment = "")
        {
            return AddServiceReceipt("1", total, comment);
        }

        public string AddPayInServiceReceiptAsJson(decimal total, string comment = "")
        {
            return PrintAsJson(() => AddPayInServiceReceipt(total, comment));
        }

        public JsonElement AddPayOutServiceReceipt(decimal total, string comment = "")
        {
            return AddServiceReceipt("2", total, comment);
        }

        public string AddPayOutServiceReceiptAsJson(decimal total, string comment = "")
        {
            return PrintAsJson(() => AddPayOutServiceReceipt(total, comment));
        }

        public List<JsonElement> GetServiceReceipts()
        {
            return ExtractList("listServiceReceipt");
        }

        public string GetServiceReceiptsAsJson()
        {
            return PrintAsJson(() => GetServiceReceipts());
        }

        public List<JsonElement> GetServiceReceiptsBy(string type, string startValue, string endValue)
        {
            var payload = new JsonObject
            {
                { "type", type },
                { "beginvalue", startValue },
                { "endvalue", endValue }
            };
            return ExtractList("listbyperiodServiceReceipt", payload);
        }

        public string GetServiceReceiptsByAsJson(string type, string startValue, string endValue)
        {
            return PrintAsJson(() => GetServiceReceiptsBy(type, startValue, endValue));
        }

        public JsonElement GetServiceReceiptByCustomId(string id)
        {
            return GetItemByCustomId("requestbyeguidServiceReceipt", id);
        }

        public string GetServiceReceiptByCustomIdAsJson(string id)
        {
            return PrintAsJson(() => GetServiceReceiptByCustomId(id));
        }

        public JsonElement GetServiceReceiptContent(string guid)
        {
            return GetItemContent("gettxtServiceReceipt", guid);
        }

        public string GetServiceReceiptContentAsJson(string guid)
        {
            return PrintAsJson(() => GetServiceReceiptContent(guid));
        }

        public string OutputServiceReceipt(string guid, string type)
        {
            return OutputItem("printServiceReceipt", guid, type);
        }

        public bool SendServiceReceipt(string guid, string recipient)
        {
            return SendItem("sendServiceReceipt", guid, "1", recipient);
        }

        #endregion

        #region QR sales

        public string CreateQrDraft(string json)
        {
            var payload = new JsonObject
            {
                { "json", json }
            };
            return PrintAsJson(() => CallWithToken("postjsonforqrsales", payload));
        }

        #endregion

        private List<JsonElement> ExtractList(string action, JsonObject payload = null)
        {
            try
            {
                var result = CallWithToken(action, payload);
                return result.GetProperty("list").Deserialize<List<JsonElement>>();
            }
            catch (FiscalException e)
            {
                if (e.Message == EmptyListError)
                {
                    return new List<JsonElement>();
                }
                else
                {
                    throw e;
                }
            }
        }

        private JsonElement GetItemByCustomId(string action, string id)
        {
            var payload = new JsonObject
            {
                { "eguid", id }
            };
            return CallWithToken(action, payload);
        }

        private JsonElement GetItemContent(string action, string guid)
        {
            var payload = new JsonObject
            {
                { "guid", guid }
            };
            return CallWithToken(action, payload);
        }

        private string OutputItem(string action, string guid, string type)
        {
            try
            {
                var payload = new JsonObject
                {
                    { "guid", guid },
                    { "type", type }
                };
                var result = CallWithToken(action, payload);
                return result.GetProperty("filebase64").GetString();
            }
            catch (Exception e)
            {
                return "ERROR: " + e.Message;
            }
        }

        private bool SendItem(string action, string guid, string type, string recipient)
        {
            try
            {
                var payload = new JsonObject
                {
                    { "guid", guid },
                    { "type", type },
                    { "recipient", recipient }
                };
                CallWithToken(action, payload);
            }
            catch (Exception)
            {
                return false;
            }
            return true;
        }
    }
}
