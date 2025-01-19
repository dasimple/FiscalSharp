using Dixatrix.Fiscal.Trade.Actions;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text.Json;

namespace Dixatrix.Fiscal.Trade
{
    [ComVisible(true)]
    public sealed class FiscalTradeClient : FiscalClient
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
            return PrintAsJson(() => GetGoods(includeImages));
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
            return PrintAsJson(() => AddFiscalReceipt(payload));
        }

        /* public void AddFiscalReceiptAsJson(GetGoods.Params payload)
        {
            // TODO: future for COM usability
        } */

        public List<object> GetFiscalReceipts()
        {
            try
            {
                var result = CallWithToken<GetFiscalReceipts.Result>("listFiscalReceipt");
                return result.FiscalReceipts;
            } catch (FiscalException e)
            {
                if (e.Message == "Lista este nula")
                {
                    return new List<object>();
                } else
                {
                    throw e;
                }
            }
        }

        public string GetFiscalReceiptsAsJson()
        {
            return PrintAsJson(() => GetFiscalReceipts());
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
            return PrintAsJson(() => GetFiscalReceiptByCustomId(id));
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
            return PrintAsJson(() => GetFiscalReceiptContent(guid));
        }

        public string OutputFiscalReceipt(string guid, string type)
        {
            return OutputItem("printFiscalReceipt", new PrintFiscalReceipt.Params()
            {
                Id = guid,
                Type = type
            });
        }

        public bool SendFiscalReceipt(string guid, string type, string recipient)
        {
            return SendItem("sendFiscalReceipt", new SendFiscalReceipt.Params()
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
            return PrintAsJson(() => AddFiscalReport(payload));
        }

        public List<object> GetFiscalReports()
        {
            try
            {
                var result = CallWithToken<GetFiscalReports.Result>("listFiscalReport");
                return result.FiscalReports;
            }
            catch (FiscalException e)
            {
                if (e.Message == "Lista este nula")
                {
                    return new List<object>();
                }
                else
                {
                    throw e;
                }
            }
        }

        public string GetFiscalReportsAsJson()
        {
            return PrintAsJson(() => GetFiscalReports());
        }

        public string OutputFiscalReport(string guid, string type)
        {
            return OutputItem("printFiscalReport", new PrintFiscalReport.Params()
            {
                Id = guid,
                Type = type
            });
        }

        public bool SendFiscalReport(string guid, string type, string recipient)
        {
            return SendItem("sendFiscalReport", new SendFiscalReport.Params()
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
            return PrintAsJson(() => AddReport(payload));
        }

        public List<object> GetReports()
        {
            try
            {
                var result = CallWithToken<GetReports.Result>("listReport");
                return result.Reports;
            }
            catch (FiscalException e)
            {
                if (e.Message == "Lista este nula")
                {
                    return new List<object>();
                }
                else
                {
                    throw e;
                }
            }
        }

        public string GetReportsAsJson()
        {
            return PrintAsJson(() => GetReports());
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
            return PrintAsJson(() => GetReportByCustomId(id));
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
            return PrintAsJson(() => GetReportContent(guid));
        }

        public string OutputReport(string guid, string type)
        {
            return OutputItem("printReport", new PrintReport.Params()
            {
                Id = guid,
                Type = type
            });
        }

        public bool SendReport(string guid, string type, string recipient)
        {
            return SendItem("sendReport", new SendReport.Params()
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
            return PrintAsJson(() => AddServiceReceipt(payload));
        }

        public List<object> GetServiceReceipts()
        {
            try
            {
                var result = CallWithToken<GetServiceReceipts.Result>("listServiceReceipt");
                return result.ServiceReceipts;
            }
            catch (FiscalException e)
            {
                if (e.Message == "Lista este nula")
                {
                    return new List<object>();
                }
                else
                {
                    throw e;
                }
            }
        }

        public string GetServiceReceiptsAsJson()
        {
            return PrintAsJson(() => GetServiceReceipts());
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
            return PrintAsJson(() => GetServiceReceiptByCustomId(id));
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
            return PrintAsJson(() => GetServiceReceiptContent(guid));
        }

        public string OutputServiceReceipt(string guid, string type)
        {
            return OutputItem("printServiceReceipt", new PrintServiceReceipt.Params()
            {
                Id = guid,
                Type = type
            });
        }

        public bool SendServiceReceipt(string guid, string type, string recipient)
        {
            return SendItem("sendServiceReceipt", new SendServiceReceipt.Params()
            {
                Id = guid,
                Type = type,
                Recipient = recipient
            });
        }

        private string OutputItem<P>(string action, P payload)
        {
            try
            {
                var result = CallWithToken<P, object>(action, payload);
                var element = JsonSerializer.SerializeToElement(result);
                return element.GetProperty("FileContent").GetString();
            }
            catch (Exception e)
            {
                return "ERROR: " + e.Message;
            }
        }

        #endregion

        private bool SendItem<P>(string action, P payload)
        {
            try
            {
                CallWithToken<P, object>(action, payload);
            }
            catch (Exception)
            {
                return false;
            }
            return true;
        }
    }
}
