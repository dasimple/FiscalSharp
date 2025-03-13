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

        public JsonElement AddFiscalReceipt(AddFiscalReceipt payload)
        {
            return CallWithToken<AddFiscalReceipt, JsonElement>("addFiscalReceipt", payload);
        }

        public string AddFiscalReceiptAsJson(string json)
        {
            var payload = JsonSerializer.Deserialize<AddFiscalReceipt>(json);
            return PrintAsJson(() => AddFiscalReceipt(payload));
        }

        /* public void AddFiscalReceiptAsJson(GetGoods.Params payload)
        {
            // TODO: future for COM usability
        } */

        public List<JsonElement> GetFiscalReceipts()
        {
            return ExtractList("listFiscalReceipt");
        }

        public List<JsonElement> GetFiscalReceipts(string type, string startValue, string endValue)
        {
            var payload = new JsonObject
            {
                { "type", type },
                { "beginvalue", startValue },
                { "endvalue", endValue }
            };
            return ExtractList("listbyperiodFiscalReceipt", payload);
        }

        public string GetFiscalReceiptsAsJson()
        {
            return PrintAsJson(() => GetFiscalReceipts());
        }

        public string GetFiscalReceiptsAsJson(string type, string startValue, string endValue)
        {
            return PrintAsJson(() => GetFiscalReceipts(type, startValue, endValue));
        }

        public JsonElement GetFiscalReceiptByCustomId(string id)
        {
            var payload = new JsonObject
            {
                { "eguid", id }
            };
            return CallWithToken<JsonObject, JsonElement>("requestbyeguidFiscalReceipt", payload);
        }

        public string GetFiscalReceiptByCustomIdAsJson(string id)
        {
            return PrintAsJson(() => GetFiscalReceiptByCustomId(id));
        }

        public FiscalReceiptText GetFiscalReceiptContent(string guid)
        {
            var payload = new JsonObject
            {
                { "guid", guid }
            };
            return CallWithToken<JsonObject, FiscalReceiptText>("gettxtFiscalReceipt", payload);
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
            return CallWithToken<JsonObject, JsonElement>("addFiscalReport", payload);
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
            return CallWithToken<JsonObject, JsonElement>("addReport", payload);
        }

        public string AddReportAsJson(string type, string notes = "", string comment = "")
        {
            return PrintAsJson(() => AddReport(type, notes, comment));
        }

        public List<JsonElement> GetReports()
        {
            return ExtractList("listReport");
        }

        public List<JsonElement> GetReports(string type, string startValue, string endValue)
        {
            var payload = new JsonObject
            {
                { "type", type },
                { "beginvalue", startValue },
                { "endvalue", endValue }
            };
            return ExtractList("listbyperiodReport", payload);
        }

        public string GetReportsAsJson()
        {
            return PrintAsJson(() => GetReports());
        }

        public string GetReportsAsJson(string type, string startValue, string endValue)
        {
            return PrintAsJson(() => GetReports(type, startValue, endValue));
        }

        public JsonElement GetReportByCustomId(string id)
        {
            var payload = new JsonObject
            {
                { "eguid", id }
            };
            return CallWithToken<JsonObject, JsonElement>("requestbyeguidReport", payload);
        }

        public string GetReportByCustomIdAsJson(string id)
        {
            return PrintAsJson(() => GetReportByCustomId(id));
        }

        public ReportText GetReportContent(string guid)
        {
            var payload = new JsonObject
            {
                { "guid", guid }
            };
            return CallWithToken<JsonObject, ReportText>("gettxtReport", payload);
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
            return CallWithToken<JsonObject, JsonElement>("addServiceReceipt", payload);
        }

        public string AddServiceReceiptAsJson(string type, decimal total, string comment = "")
        {
            return PrintAsJson(() => AddServiceReceipt(type, total, comment));
        }

        public List<JsonElement> GetServiceReceipts()
        {
            return ExtractList("listServiceReceipt");
        }

        public List<JsonElement> GetServiceReceipts(string type, string startValue, string endValue)
        {
            var payload = new JsonObject
            {
                { "type", type },
                { "beginvalue", startValue },
                { "endvalue", endValue }
            };
            return ExtractList("listbyperiodServiceReceipt", payload);
        }

        public string GetServiceReceiptsAsJson()
        {
            return PrintAsJson(() => GetServiceReceipts());
        }

        public string GetServiceReceiptsAsJson(string type, string startValue, string endValue)
        {
            return PrintAsJson(() => GetServiceReceipts(type, startValue, endValue));
        }

        public JsonElement GetServiceReceiptByCustomId(string id)
        {
            var payload = new JsonObject
            {
                { "eguid", id }
            };
            return CallWithToken<JsonObject, JsonElement>("requestbyeguidServiceReceipt", payload);
        }

        public string GetServiceReceiptByCustomIdAsJson(string id)
        {
            return PrintAsJson(() => GetServiceReceiptByCustomId(id));
        }

        public ServiceReceiptText GetServiceReceiptContent(string guid)
        {
            var payload = new JsonObject
            {
                { "guid", guid }
            };
            return CallWithToken<JsonObject, ServiceReceiptText>("gettxtServiceReceipt", payload);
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

        #region QR sales

        public string CreateQrDraft(string json)
        {
            var payload = new JsonObject
            {
                { "json", json }
            };
            return PrintAsJson(() => CallWithToken<JsonObject, JsonElement>("postjsonforqrsales", payload));
        }

        #endregion

        private List<JsonElement> ExtractList(string action, JsonObject payload = null)
        {
            try
            {
                var result = CallWithToken<JsonObject, JsonElement>(action, payload);
                return result.GetProperty("list").Deserialize<List<JsonElement>>();
            }
            catch (FiscalException e)
            {
                if (e.Message == "Lista este nula")
                {
                    return new List<JsonElement>();
                }
                else
                {
                    throw e;
                }
            }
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
                var result = CallWithToken<JsonObject, JsonElement>(action, payload);
                return result.GetProperty("filebase64").GetString();
            }
            catch (Exception e)
            {
                return "ERROR: " + e.Message;
            }
        }

        #endregion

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
                CallWithToken<JsonObject, JsonElement>(action, payload);
            }
            catch (Exception)
            {
                return false;
            }
            return true;
        }
    }
}
