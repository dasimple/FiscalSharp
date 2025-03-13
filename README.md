For COM:

COMObject - Dixatrix.Fiscal.Trade.FiscalTradeClient

com.Connect("url"[, "httpUser"][, "httpPassword"][, timeoutSecs])
com.Authenticate("username", "password", "clientId"[, "notes"])

com.ExecuteAsJson("action")
com.ExecuteWithAsJson("action", "{...}")

com.GetGoodsAsJson()
com.AddFiscalReceiptAsJson(“{...}”)
com.GetFiscalReceiptsAsJson()
com.GetFiscalReceiptsByAsJson(type, start, end)
com.GetFiscalReceiptByCustomIdAsJson(“eguid”)
com.GetFiscalReceiptContentAsJson(“guid”)
com.OutputFiscalReceipt(“guid”, “type”)
com.SendFiscalReceipt(“guid”, “type”, “recipient”)

com.AddFiscalReportAsJson(type, start, end, comment)
com.GetFiscalReportsAsJson()
com.OutputFiscalReport(“guid”, “type”)
com.SendFiscalReport(“guid”, “recipient”)

com.AddReportAsJson(type, notes, comment)
com.GetReportsAsJson()
com.GetReportsByAsJson(type, start, end)
com.GetReportByCustomIdAsJson(“eguid”)
com.GetReportContentAsJson(“guid”)
com.OutputReport(“guid”, “type”)
com.SendReport(“guid”, “recipient”)

com.AddServiceReceiptAsJson(type, total, comment)
com.GetServiceReceiptsAsJson()
com.GetServiceReceiptsByAsJson(type, start, end)
com.GetServiceReceiptByCustomIdAsJson(“eguid”)
com.GetServiceReceiptContentAsJson(“guid”)
com.OutputServiceReceipt(“guid”, “type”)
com.SendServiceReceipt(“guid”, “recipient”)

com.CreateQrDraft(json)
