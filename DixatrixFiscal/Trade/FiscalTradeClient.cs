using DaSimple.FiscalTrade.Actions;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text.Json;

namespace Dixatrix.Fiscal.Trade
{
    [ComVisible(true)]
    public class FiscalTradeClient : FiscalClient
    {
        #region Goods

        public List<object> GetGoods(bool includeImages = false)
        {
            var result = CallWithToken<GetGoods.Params, GetGoods.Result>("getlistofgoods", new GetGoods.Params()
            {
                WithImage = includeImages
            });
            return result.Goods;
        }

        public string GetGoodsAsJson(bool includeImages = false)
        {
            return JsonSerializer.Serialize(GetGoods(includeImages));
        }

        #endregion

        #region Fiscal receipts

        public AddFiscalReceipt.Result AddFiscalReceipt(AddFiscalReceipt.Params payload)
        {
            return CallWithToken<AddFiscalReceipt.Params, AddFiscalReceipt.Result>("addFiscalReceipt", payload);
        }

        public string AddFiscalReceiptAsJson(string json)
        {
            var payload = JsonSerializer.Deserialize<AddFiscalReceipt.Params>(json);
            return JsonSerializer.Serialize(AddFiscalReceipt(payload));
        }

        public void AddFiscalReceipt(GetGoods.Params payload)
        {
            // TODO: future for COM usability
        }

        public List<object> GetFiscalReceipts()
        {
            var result = CallWithToken<GetFiscalReceipts.Result>("listFiscalReceipt");
            return result.FiscalReceipts;
        }

        public string GetFiscalReceiptsAsJson()
        {
            return JsonSerializer.Serialize(GetFiscalReceipts());
        }

        public GetFiscalReceiptByEid.Result GetFiscalReceiptByCustomId(string id)
        {
            return CallWithToken<GetFiscalReceiptByEid.Params, GetFiscalReceiptByEid.Result>("requestbyeguidFiscalReceipt", new GetFiscalReceiptByEid.Params()
            {
                Id = id
            });
        }

        public string GetFiscalReceiptByCustomIdAsJson(string id)
        {
            return JsonSerializer.Serialize(GetFiscalReceiptByCustomId(id));
        }

        public GetFiscalReceiptContent.Result GetFiscalReceiptContent(string guid)
        {
            return CallWithToken<GetFiscalReceiptContent.Params, GetFiscalReceiptContent.Result>("gettxtFiscalReceipt", new GetFiscalReceiptContent.Params()
            {
                Id = guid
            });
        }

        public string GetFiscalReceiptContentAsJson(string guid)
        {
            return JsonSerializer.Serialize(GetFiscalReceiptContent(guid));
        }

        public string OutputFiscalReceipt(string guid, string type)
        {
            var result = CallWithToken<PrintFiscalReceipt.Params, PrintFiscalReceipt.Result>("printFiscalReceipt", new PrintFiscalReceipt.Params()
            {
                Id = guid,
                Type = type
            });
            return result.FileContent;
        }

        public void SendFiscalReceipt(string guid, string type, string recipient)
        {
            CallWithToken<SendFiscalReceipt.Params, object>("sendFiscalReceipt", new SendFiscalReceipt.Params()
            {
                Id = guid,
                Type = type,
                Recipient = recipient
            });
        }

        #endregion

        #region Fiscal reports

        public AddFiscalReport.Result AddFiscalReport(AddFiscalReport.Params payload)
        {
            return CallWithToken<AddFiscalReport.Params, AddFiscalReport.Result>("addFiscalReport", payload);
        }

        public string AddFiscalReportAsJson(string json)
        {
            var payload = JsonSerializer.Deserialize<AddFiscalReport.Params>(json);
            return JsonSerializer.Serialize(AddFiscalReport(payload));
        }

        public List<object> GetFiscalReports()
        {
            var result = CallWithToken<GetFiscalReports.Result>("listFiscalReport");
            return result.FiscalReports;
        }

        public string GetFiscalReportsAsJson()
        {
            return JsonSerializer.Serialize(GetFiscalReports());
        }

        public string OutputFiscalReport(string guid, string type)
        {
            var result = CallWithToken<PrintFiscalReport.Params, PrintFiscalReport.Result>("printFiscalReport", new PrintFiscalReport.Params()
            {
                Id = guid,
                Type = type
            });
            return result.FileContent;
        }

        public void SendFiscalReport(string guid, string type, string recipient)
        {
            CallWithToken<SendFiscalReport.Params, object>("sendFiscalReport", new SendFiscalReport.Params()
            {
                Id = guid,
                Type = type,
                Recipient = recipient
            });
        }

        #endregion

        #region Reports

        public AddReport.Result AddReport(AddReport.Params payload)
        {
            return CallWithToken<AddReport.Params, AddReport.Result>("addReport", payload);
        }

        public string AddReportAsJson(string json)
        {
            var payload = JsonSerializer.Deserialize<AddReport.Params>(json);
            return JsonSerializer.Serialize(AddReport(payload));
        }

        public List<object> GetReports()
        {
            var result = CallWithToken<GetReports.Result>("listReport");
            return result.Reports;
        }

        public string GetReportsAsJson()
        {
            return JsonSerializer.Serialize(GetReports());
        }

        public GetReportByEid.Result GetReportByCustomId(string id)
        {
            return CallWithToken<GetReportByEid.Params, GetReportByEid.Result>("requestbyeguidReport", new GetReportByEid.Params()
            {
                Id = id
            });
        }

        public string GetReportByCustomIdAsJson(string id)
        {
            return JsonSerializer.Serialize(GetReportByCustomId(id));
        }

        public GetReportContent.Result GetReportContent(string guid)
        {
            return CallWithToken<GetReportContent.Params, GetReportContent.Result>("gettxtReport", new GetReportContent.Params()
            {
                Id = guid
            });
        }

        public string GetReportContentAsJson(string guid)
        {
            return JsonSerializer.Serialize(GetReportContent(guid));
        }

        public string OutputReport(string guid, string type)
        {
            var result = CallWithToken<PrintReport.Params, PrintReport.Result>("printReport", new PrintReport.Params()
            {
                Id = guid,
                Type = type
            });
            return result.FileContent;
        }

        public void SendReport(string guid, string type, string recipient)
        {
            CallWithToken<SendReport.Params, object>("sendReport", new SendReport.Params()
            {
                Id = guid,
                Type = type,
                Recipient = recipient
            });
        }

        #endregion

        #region Service receipts

        public AddServiceReceipt.Result AddServiceReceipt(AddServiceReceipt.Params payload)
        {
            return CallWithToken<AddServiceReceipt.Params, AddServiceReceipt.Result>("addServiceReceipt", payload);
        }

        public string AddServiceReceiptAsJson(string json)
        {
            var payload = JsonSerializer.Deserialize<AddServiceReceipt.Params>(json);
            return JsonSerializer.Serialize(AddServiceReceipt(payload));
        }

        public List<object> GetServiceReceipts()
        {
            var result = CallWithToken<GetServiceReceipts.Result>("listServiceReceipt");
            return result.ServiceReceipts;
        }

        public string GetServiceReceiptsAsJson()
        {
            return JsonSerializer.Serialize(GetServiceReceipts());
        }

        public GetServiceReceiptByEid.Result GetServiceReceiptByCustomId(string id)
        {
            return CallWithToken<GetServiceReceiptByEid.Params, GetServiceReceiptByEid.Result>("requestbyeguidServiceReceipt", new GetServiceReceiptByEid.Params()
            {
                Id = id
            });
        }

        public string GetServiceReceiptByCustomIdAsJson(string id)
        {
            return JsonSerializer.Serialize(GetServiceReceiptByCustomId(id));
        }

        public GetServiceReceiptContent.Result GetServiceReceiptContent(string guid)
        {
            return CallWithToken<GetServiceReceiptContent.Params, GetServiceReceiptContent.Result>("gettxtServiceReceipt", new GetServiceReceiptContent.Params()
            {
                Id = guid
            });
        }

        public string GetServiceReceiptContentAsJson(string guid)
        {
            return JsonSerializer.Serialize(GetServiceReceiptContent(guid));
        }

        public string OutputServiceReceipt(string guid, string type)
        {
            var result = CallWithToken<PrintServiceReceipt.Params, PrintServiceReceipt.Result>("printServiceReceipt", new PrintServiceReceipt.Params()
            {
                Id = guid,
                Type = type
            });
            return result.FileContent;
        }

        public void SendServiceReceipt(string guid, string type, string recipient)
        {
            CallWithToken<SendServiceReceipt.Params, object>("sendServiceReceipt", new SendServiceReceipt.Params()
            {
                Id = guid,
                Type = type,
                Recipient = recipient
            });
        }

        #endregion
    }
}
